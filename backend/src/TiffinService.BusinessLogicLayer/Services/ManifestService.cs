using TiffinService.BusinessEntities.DTOs;
using TiffinService.BusinessEntities.Mappings;
using TiffinService.BusinessLogicLayer.Interfaces;
using TiffinService.DataEntities;
using TiffinService.DataEntities.Entities;
using TiffinService.RepositoryLayer.Interfaces;

namespace TiffinService.BusinessLogicLayer.Services;

public class ManifestService : IManifestService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IQrService _qrService;
    private readonly INotificationService _notificationService;

    public ManifestService(
        IUnitOfWork unitOfWork,
        IQrService qrService,
        INotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _qrService = qrService;
        _notificationService = notificationService;
    }

    public async Task<int> GenerateDailyManifestAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        var activeSubscriptions = await _unitOfWork.Subscriptions.GetActiveSubscriptionsForDateAsync(date, cancellationToken);
        var absentStudentIds = await _unitOfWork.Students.GetAbsentStudentIdsForDateAsync(date, cancellationToken);
        var existingDeliveryStudentIds = await _unitOfWork.Deliveries.GetExistingDeliveryStudentIdsForDateAsync(date, cancellationToken);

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

            await _unitOfWork.Deliveries.AddAsync(delivery, cancellationToken);
            createdCount++;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return createdCount;
    }

    public async Task<List<RiderPickupItemDto>> GetRiderPickupManifestAsync(Guid riderId, DateOnly date, CancellationToken cancellationToken = default)
    {
        var assignedAreaIds = await _unitOfWork.Riders.GetAssignedAreaIdsAsync(riderId, cancellationToken);
        var list = await _unitOfWork.Deliveries.GetRiderPickupManifestAsync(assignedAreaIds, date, cancellationToken);

        return list.Select(d => d.ToRiderPickupItemDto()).ToList();
    }

    public async Task<bool> RecordPickupScanAsync(string qrToken, Guid riderId, double? lat, double? lng, CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var student = await _unitOfWork.Students.GetByQrTokenAsync(qrToken, includeSchool: false, cancellationToken);
        if (student == null && _qrService.ValidateQrToken(qrToken, out var studentId, out _))
        {
            student = await _unitOfWork.Students.GetByIdAsync(studentId, cancellationToken);
        }

        if (student == null) return false;

        var delivery = await _unitOfWork.Deliveries.GetForStudentAndDateAsync(student.Id, today, cancellationToken);
        if (delivery == null)
        {
            delivery = new DailyDelivery
            {
                Id = Guid.NewGuid(),
                DeliveryDate = today,
                StudentId = student.Id,
                Status = DailyTiffinStatus.Scheduled
            };
            await _unitOfWork.Deliveries.AddAsync(delivery, cancellationToken);
        }

        if (delivery.Status == DailyTiffinStatus.AbsentByParent)
            return false;

        delivery.Status = DailyTiffinStatus.CollectedFromHome;
        delivery.CollectedAt = DateTime.UtcNow;
        delivery.CollectionRiderId = riderId;

        var subscription = await _unitOfWork.Subscriptions.GetActiveSubscriptionForStudentAsync(student.Id, cancellationToken);
        if (subscription != null && subscription.RemainingDays > 0)
        {
            subscription.RemainingDays--;
            if (subscription.RemainingDays <= 3 && !subscription.LowBalanceAlertSent)
            {
                subscription.LowBalanceAlertSent = true;
                var parentUser = await _unitOfWork.Users.GetByParentIdAsync(student.ParentId, cancellationToken);
                if (parentUser != null)
                {
                    await _notificationService.SendLowBalanceAlertAsync(
                        subscription.Id, parentUser.PhoneNumber, student.FullName, subscription.RemainingDays);
                }
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _notificationService.SendDeliveryUpdateAsync(student.Id, "COLLECTED_FROM_HOME", $"Tiffin collected from home for {student.FullName}");
        return true;
    }

    public async Task<bool> RecordHubInwardAsync(Guid hubId, Guid riderId, List<Guid> deliveryIds, CancellationToken cancellationToken = default)
    {
        var deliveries = await _unitOfWork.Deliveries.GetByIdsAsync(deliveryIds, cancellationToken);

        foreach (var delivery in deliveries)
        {
            delivery.Status = DailyTiffinStatus.AtCollectionHub;
            delivery.HubReceivedAt = DateTime.UtcNow;
            delivery.HubId = hubId;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<HubSegregateResultDto> ProcessHubSegregationScanAsync(Guid hubId, string qrToken, CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var student = await _unitOfWork.Students.GetByQrTokenAsync(qrToken, includeSchool: true, cancellationToken);
        if (student == null && _qrService.ValidateQrToken(qrToken, out var studentId, out _))
        {
            student = await _unitOfWork.Students.GetWithSchoolAsync(studentId, cancellationToken);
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

        var delivery = await _unitOfWork.Deliveries.GetForStudentAndDateAsync(student.Id, today, cancellationToken);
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
            await _unitOfWork.Deliveries.AddAsync(delivery, cancellationToken);
        }

        var crateLabel = $"CRATE-{student.School.Code}-01";
        delivery.Status = DailyTiffinStatus.SortedForSchool;
        delivery.HubSortedAt = DateTime.UtcNow;
        delivery.SchoolCrateLabel = crateLabel;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var totalSortedForSchool = await _unitOfWork.Deliveries.CountSortedForSchoolAsync(student.SchoolId, today, cancellationToken);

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
        var schoolDeliveries = await _unitOfWork.Deliveries.GetReadyForSchoolDeliveryAsync(schoolId, today, cancellationToken);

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

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<OperationsDashboardStatsDto> GetDashboardStatsAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        var deliveries = await _unitOfWork.Deliveries.GetByDateAsync(date, includeStudentAndSchool: false, cancellationToken);
        var activeStudents = await _unitOfWork.Students.CountActiveAsync(cancellationToken);
        var expiringCount = await _unitOfWork.Subscriptions.CountExpiringSoonAsync(3, cancellationToken);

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
