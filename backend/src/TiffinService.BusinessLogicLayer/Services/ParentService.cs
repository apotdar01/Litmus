using QRCoder;
using TiffinService.BusinessEntities.DTOs;
using TiffinService.BusinessEntities.Mappings;
using TiffinService.BusinessLogicLayer.Interfaces;
using TiffinService.DataEntities;
using TiffinService.DataEntities.Entities;
using TiffinService.RepositoryLayer.Interfaces;

namespace TiffinService.BusinessLogicLayer.Services;

public class ParentService : IParentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IQrService _qrService;

    public ParentService(IUnitOfWork unitOfWork, IQrService qrService)
    {
        _unitOfWork = unitOfWork;
        _qrService = qrService;
    }

    public async Task<List<StudentDto>> GetStudentsAsync(Guid parentId, CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var students = await _unitOfWork.Students.GetStudentsForParentAsync(parentId, today, cancellationToken);
        return students.Select(s => s.ToDto()).ToList();
    }

    public async Task<ServiceResult<StudentDto>> RegisterStudentAsync(Guid parentId, RegisterStudentRequest request, CancellationToken cancellationToken = default)
    {
        var school = await _unitOfWork.Master.GetSchoolByIdAsync(request.SchoolId, cancellationToken);
        if (school == null)
            return ServiceResult<StudentDto>.BadRequest("Invalid SchoolId.");

        var area = await _unitOfWork.Master.GetAreaByIdAsync(request.AreaId, cancellationToken);
        if (area == null)
            return ServiceResult<StudentDto>.BadRequest("Invalid AreaId.");

        var studentId = Guid.NewGuid();
        var qrToken = _qrService.GenerateQrToken(studentId);

        var student = new Student
        {
            Id = studentId,
            ParentId = parentId,
            FullName = request.FullName,
            SchoolId = request.SchoolId,
            AreaId = request.AreaId,
            GradeSection = request.GradeSection,
            RollNumber = request.RollNumber,
            HomeAddress = request.HomeAddress,
            Landmark = request.Landmark,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            QrCodeToken = qrToken,
            IsActive = true
        };

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var sub = new Subscription
        {
            Id = Guid.NewGuid(),
            StudentId = student.Id,
            PlanName = $"Monthly Standard ({request.SubscriptionPlanDays} Days)",
            TotalDays = request.SubscriptionPlanDays,
            RemainingDays = request.SubscriptionPlanDays,
            StartDate = today,
            EndDate = today.AddDays(request.SubscriptionPlanDays + 8), // Buffer for weekends
            Status = SubscriptionStatus.Active,
            PricePaid = request.Price
        };

        student.Subscriptions.Add(sub);
        await _unitOfWork.Students.AddAsync(student, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<StudentDto>.Ok(student.ToDto(school, area));
    }

    public async Task<ServiceResult<string>> MarkAbsenceAsync(MarkAbsenceRequest request, CancellationToken cancellationToken = default)
    {
        if (!DateOnly.TryParse(request.AbsenceDate, out var date))
        {
            return ServiceResult<string>.BadRequest("Invalid date format. Use YYYY-MM-DD.");
        }

        var existing = await _unitOfWork.Students.GetAbsenceAsync(request.StudentId, date, cancellationToken);
        if (existing == null)
        {
            await _unitOfWork.Students.AddAbsenceAsync(new StudentAbsence
            {
                Id = Guid.NewGuid(),
                StudentId = request.StudentId,
                AbsenceDate = date,
                Reason = request.Reason ?? "Parent marked absent/holiday"
            }, cancellationToken);
        }

        // Also if a delivery was already scheduled for today, mark it as AbsentByParent so rider won't visit!
        var delivery = await _unitOfWork.Deliveries.GetForStudentAndDateAsync(request.StudentId, date, cancellationToken);
        if (delivery != null && delivery.Status == DailyTiffinStatus.Scheduled)
        {
            delivery.Status = DailyTiffinStatus.AbsentByParent;
            delivery.NotesOrFailureReason = request.Reason ?? "Parent marked absent before morning cutoff";
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ServiceResult<string>.Ok("Absence/Holiday marked successfully. Tiffin will not be collected, saving meal credit.");
    }

    public async Task<ServiceResult<string>> RenewSubscriptionAsync(RenewSubscriptionRequest request, CancellationToken cancellationToken = default)
    {
        var student = await _unitOfWork.Students.GetWithSubscriptionsAsync(request.StudentId, cancellationToken);
        if (student == null)
            return ServiceResult<string>.NotFound("Student not found.");

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var sub = new Subscription
        {
            Id = Guid.NewGuid(),
            StudentId = student.Id,
            PlanName = $"Monthly Renewal ({request.TotalDays} Meals)",
            TotalDays = request.TotalDays,
            RemainingDays = request.TotalDays,
            StartDate = today,
            EndDate = today.AddDays(request.TotalDays + 10),
            Status = SubscriptionStatus.Active,
            PricePaid = request.Price,
            PaymentRef = request.TransactionReference,
            LowBalanceAlertSent = false
        };

        student.Subscriptions.Add(sub);

        var payment = new PaymentRecord
        {
            Id = Guid.NewGuid(),
            SubscriptionId = sub.Id,
            Amount = request.Price,
            PaymentMethod = request.PaymentMethod,
            TransactionReference = request.TransactionReference,
            Status = PaymentStatus.Completed,
            PaidAt = DateTime.UtcNow
        };
        await _unitOfWork.Subscriptions.AddPaymentRecordAsync(payment, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ServiceResult<string>.Ok("Subscription renewed successfully!");
    }

    public async Task<ServiceResult<byte[]>> GetQrBadgePngAsync(Guid studentId, CancellationToken cancellationToken = default)
    {
        var student = await _unitOfWork.Students.GetWithSchoolAsync(studentId, cancellationToken);
        if (student == null)
            return ServiceResult<byte[]>.NotFound();

        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeData = qrGenerator.CreateQrCode(student.QrCodeToken, QRCodeGenerator.ECCLevel.Q);
        var pngByteQrCode = new PngByteQRCode(qrCodeData);
        var qrCodeBytes = pngByteQrCode.GetGraphic(20);

        return ServiceResult<byte[]>.Ok(qrCodeBytes);
    }
}
