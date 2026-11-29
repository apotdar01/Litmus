using Microsoft.EntityFrameworkCore;
using TiffinService.Application.DTOs;
using TiffinService.Application.Interfaces;
using TiffinService.Domain;
using TiffinService.Domain.Entities;

namespace TiffinService.Application.Services;

public class ManifestService : IManifestService
{
    private readonly IApplicationDbContext _context;
    private readonly IQrService _qrService;
    private readonly INotificationService _notificationService;

    public ManifestService(
        IApplicationDbContext context,
        IQrService qrService,
        INotificationService notificationService)
    {
        _context = context;
        _qrService = qrService;
        _notificationService = notificationService;
    }

    public async Task<int> GenerateDailyManifestAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        // 1. Get all active subscriptions that cover this date and have remaining days > 0
        var activeSubscriptions = await _context.Subscriptions
            .Include(s => s.Student)
            .Where(s => s.Status == SubscriptionStatus.Active 
                     && s.StartDate <= date 
                     && s.EndDate >= date 
                     && s.RemainingDays > 0)
            .ToListAsync(cancellationToken);

        // 2. Get students marked absent for this date
        var absentStudentIds = await _context.StudentAbsences
            .Where(a => a.AbsenceDate == date)
            .Select(a => a.StudentId)
            .Distinct()
            .ToListAsync(cancellationToken);

        // 3. Get already generated deliveries for this date
        var existingDeliveryStudentIds = await _context.DailyDeliveries
            .Where(d => d.DeliveryDate == date)
            .Select(d => d.StudentId)
            .ToListAsync(cancellationToken);

        int createdCount = 0;

        foreach (var sub in activeSubscriptions)
        {
            if (existingDeliveryStudentIds.Contains(sub.StudentId))
                continue;

            var isAbsent = absentStudentIds.Contains(sub.StudentId);

            var delivery = new DailyDelivery
            {
                Id = Guid.NewGuid(),
                DeliveryDate = date,
                StudentId = sub.StudentId,
                Status = isAbsent ? DailyTiffinStatus.AbsentByParent : DailyTiffinStatus.Scheduled,
                NotesOrFailureReason = isAbsent ? "Marked absent by parent - meal credit saved" : null
            };

            _context.DailyDeliveries.Add(delivery);
            createdCount++;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return createdCount;
    }

    public async Task<List<RiderPickupItemDto>> GetRiderPickupManifestAsync(Guid riderId, DateOnly date, CancellationToken cancellationToken = default)
    {
        // Get areas assigned to this rider
        var assignedAreaIds = await _context.RiderAreas
            .Where(ra => ra.RiderId == riderId)
            .Select(ra => ra.AreaId)
            .ToListAsync(cancellationToken);

        // Retrieve scheduled / collected deliveries for these areas
        var query = _context.DailyDeliveries
            .Include(d => d.Student)
                .ThenInclude(s => s.School)
            .Include(d => d.Student)
                .ThenInclude(s => s.Parent)
                    .ThenInclude(p => p.User)
            .Where(d => d.DeliveryDate == date &&
                        assignedAreaIds.Contains(d.Student.AreaId) &&
                        d.Status != DailyTiffinStatus.AbsentByParent);

        var list = await query.ToListAsync(cancellationToken);

        return list.Select(d => new RiderPickupItemDto(
            DeliveryId: d.Id,
            StudentId: d.StudentId,
            StudentName: d.Student.FullName,
            GradeSection: d.Student.GradeSection,
            SchoolName: d.Student.School.Name,
            SchoolCode: d.Student.School.Code,
            HomeAddress: d.Student.HomeAddress,
            Landmark: d.Student.Landmark,
            ParentName: d.Student.Parent.User.FullName,
            ParentPhone: d.Student.Parent.User.PhoneNumber,
            Latitude: d.Student.Latitude,
            Longitude: d.Student.Longitude,
            Status: d.Status.ToString(),
            QrCodeToken: d.Student.QrCodeToken
        )).ToList();
    }

    public async Task<bool> RecordPickupScanAsync(string qrToken, Guid riderId, double? lat, double? lng, CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        // Find student matching token
        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.QrCodeToken == qrToken, cancellationToken);

        if (student == null)
        {
            if (_qrService.ValidateQrToken(qrToken, out var studentId, out _))
            {
                student = await _context.Students.FindAsync(new object[] { studentId }, cancellationToken);
            }
        }

        if (student == null) return false;

        var delivery = await _context.DailyDeliveries
            .FirstOrDefaultAsync(d => d.StudentId == student.Id && d.DeliveryDate == today, cancellationToken);

        if (delivery == null)
        {
            // Auto-create if manifest was not yet run
            delivery = new DailyDelivery
            {
                Id = Guid.NewGuid(),
                DeliveryDate = today,
                StudentId = student.Id,
                Status = DailyTiffinStatus.Scheduled
            };
            _context.DailyDeliveries.Add(delivery);
        }

        if (delivery.Status == DailyTiffinStatus.AbsentByParent)
            return false;

        delivery.Status = DailyTiffinStatus.CollectedFromHome;
        delivery.CollectedAt = DateTime.UtcNow;
        delivery.CollectionRiderId = riderId;

        // Deduct 1 day from active subscription if not already deducted
        var subscription = await _context.Subscriptions
            .FirstOrDefaultAsync(s => s.StudentId == student.Id && s.Status == SubscriptionStatus.Active, cancellationToken);

        if (subscription != null && subscription.RemainingDays > 0)
        {
            subscription.RemainingDays--;
            if (subscription.RemainingDays <= 3 && !subscription.LowBalanceAlertSent)
            {
                subscription.LowBalanceAlertSent = true;
                var parentUser = await _context.Users
                    .Where(u => u.ParentProfile!.Id == student.ParentId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (parentUser != null)
                {
                    await _notificationService.SendLowBalanceAlertAsync(
                        subscription.Id, parentUser.PhoneNumber, student.FullName, subscription.RemainingDays);
                }
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        await _notificationService.SendDeliveryUpdateAsync(student.Id, "COLLECTED_FROM_HOME", $"Tiffin collected from home for {student.FullName}");
        return true;
    }

    public async Task<bool> RecordHubInwardAsync(Guid hubId, Guid riderId, List<Guid> deliveryIds, CancellationToken cancellationToken = default)
    {
        var deliveries = await _context.DailyDeliveries
            .Where(d => deliveryIds.Contains(d.Id))
            .ToListAsync(cancellationToken);

        foreach (var delivery in deliveries)
        {
            delivery.Status = DailyTiffinStatus.AtCollectionHub;
            delivery.HubReceivedAt = DateTime.UtcNow;
            delivery.HubId = hubId;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<HubSegregateResultDto> ProcessHubSegregationScanAsync(Guid hubId, string qrToken, CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var student = await _context.Students
            .Include(s => s.School)
            .FirstOrDefaultAsync(s => s.QrCodeToken == qrToken, cancellationToken);

        if (student == null)
        {
            if (_qrService.ValidateQrToken(qrToken, out var studentId, out _))
            {
                student = await _context.Students
                    .Include(s => s.School)
                    .FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);
            }
        }

        if (student == null)
        {
            return new HubSegregateResultDto(
                Success: false,
                Message: "QR Code not recognized. Student not found in system.",
                DeliveryId: null,
                StudentName: null,
                SchoolName: null,
                SchoolCode: null,
                GradeSection: null,
                SchoolCrateLabel: null,
                DropLocation: null,
                TotalSortedForSchoolToday: 0
            );
        }

        var delivery = await _context.DailyDeliveries
            .FirstOrDefaultAsync(d => d.StudentId == student.Id && d.DeliveryDate == today, cancellationToken);

        if (delivery == null)
        {
            delivery = new DailyDelivery
            {
                Id = Guid.NewGuid(),
                DeliveryDate = today,
                StudentId = student.Id,
                HubId = hubId,
                Status = DailyTiffinStatus.AtCollectionHub
            };
            _context.DailyDeliveries.Add(delivery);
        }

        var crateLabel = $"CRATE-{student.School.Code}-01";
        delivery.Status = DailyTiffinStatus.SortedForSchool;
        delivery.HubSortedAt = DateTime.UtcNow;
        delivery.SchoolCrateLabel = crateLabel;

        await _context.SaveChangesAsync(cancellationToken);

        var totalSortedForSchool = await _context.DailyDeliveries
            .Include(d => d.Student)
            .CountAsync(d => d.DeliveryDate == today && 
                             d.Student.SchoolId == student.SchoolId && 
                             d.Status == DailyTiffinStatus.SortedForSchool, cancellationToken);

        await _notificationService.SendDeliveryUpdateAsync(student.Id, "SORTED_FOR_SCHOOL", $"Tiffin sorted into {crateLabel} for {student.School.Name}");

        return new HubSegregateResultDto(
            Success: true,
            Message: $"Successfully sorted for {student.School.Name}",
            DeliveryId: delivery.Id,
            StudentName: student.FullName,
            SchoolName: student.School.Name,
            SchoolCode: student.School.Code,
            GradeSection: student.GradeSection,
            SchoolCrateLabel: crateLabel,
            DropLocation: student.School.DropLocation,
            TotalSortedForSchoolToday: totalSortedForSchool
        );
    }

    public async Task<bool> ConfirmSchoolDeliveryAsync(Guid schoolId, Guid riderId, string? receiverName, string? notes, CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var schoolDeliveries = await _context.DailyDeliveries
            .Include(d => d.Student)
            .Where(d => d.DeliveryDate == today &&
                        d.Student.SchoolId == schoolId &&
                        (d.Status == DailyTiffinStatus.SortedForSchool || d.Status == DailyTiffinStatus.OutForSchoolDelivery))
            .ToListAsync(cancellationToken);

        foreach (var delivery in schoolDeliveries)
        {
            delivery.Status = DailyTiffinStatus.DeliveredToSchool;
            delivery.DeliveredAtSchoolAt = DateTime.UtcNow;
            delivery.DeliveryRiderId = riderId;
            delivery.SchoolReceiverName = receiverName ?? "School Staff Reception";
            delivery.NotesOrFailureReason = notes;

            await _notificationService.SendDeliveryUpdateAsync(
                delivery.StudentId, 
                "DELIVERED_TO_SCHOOL", 
                $"Tiffin delivered safely at {delivery.Student.School.Name} ({delivery.SchoolReceiverName})"
            );
        }

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<OperationsDashboardStatsDto> GetDashboardStatsAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        var deliveries = await _context.DailyDeliveries
            .Where(d => d.DeliveryDate == date)
            .ToListAsync(cancellationToken);

        var activeStudents = await _context.Students
            .CountAsync(s => s.IsActive, cancellationToken);

        var expiringCount = await _context.Subscriptions
            .CountAsync(s => s.Status == SubscriptionStatus.Active && s.RemainingDays <= 3, cancellationToken);

        return new OperationsDashboardStatsDto(
            Date: date.ToString("yyyy-MM-dd"),
            TotalActiveStudents: activeStudents,
            TotalScheduledToday: deliveries.Count(d => d.Status != DailyTiffinStatus.AbsentByParent),
            TotalAbsentToday: deliveries.Count(d => d.Status == DailyTiffinStatus.AbsentByParent),
            TotalCollectedFromHome: deliveries.Count(d => d.Status == DailyTiffinStatus.CollectedFromHome),
            TotalAtCollectionHub: deliveries.Count(d => d.Status == DailyTiffinStatus.AtCollectionHub),
            TotalSortedForSchool: deliveries.Count(d => d.Status == DailyTiffinStatus.SortedForSchool),
            TotalDeliveredToSchool: deliveries.Count(d => d.Status == DailyTiffinStatus.DeliveredToSchool),
            TotalPendingPickups: deliveries.Count(d => d.Status == DailyTiffinStatus.Scheduled),
            SubscriptionsExpiringSoonCount: expiringCount
        );
    }
}
