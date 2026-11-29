using System.Drawing;
using System.Drawing.Imaging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QRCoder;
using TiffinService.Application.DTOs;
using TiffinService.Application.Interfaces;
using TiffinService.Domain;
using TiffinService.Domain.Entities;

namespace TiffinService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ParentController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly IQrService _qrService;

    public ParentController(IApplicationDbContext context, IQrService qrService)
    {
        _context = context;
        _qrService = qrService;
    }

    [HttpGet("students/{parentId}")]
    public async Task<ActionResult<List<StudentDto>>> GetStudents(Guid parentId)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var students = await _context.Students
            .Include(s => s.School)
            .Include(s => s.Area)
            .Include(s => s.Subscriptions)
            .Include(s => s.Deliveries.Where(d => d.DeliveryDate == today))
            .Where(s => s.ParentId == parentId)
            .ToListAsync();

        var result = students.Select(s =>
        {
            var activeSub = s.Subscriptions
                .OrderByDescending(sub => sub.CreatedAt)
                .FirstOrDefault();

            var todayDel = s.Deliveries.FirstOrDefault();

            return new StudentDto(
                Id: s.Id,
                FullName: s.FullName,
                SchoolId: s.SchoolId,
                SchoolName: s.School.Name,
                SchoolCode: s.School.Code,
                AreaId: s.AreaId,
                AreaName: s.Area.Name,
                GradeSection: s.GradeSection,
                RollNumber: s.RollNumber,
                HomeAddress: s.HomeAddress,
                Landmark: s.Landmark,
                QrCodeToken: s.QrCodeToken,
                IsActive: s.IsActive,
                ActiveSubscription: activeSub != null ? new SubscriptionDto(
                    activeSub.Id,
                    activeSub.StudentId,
                    activeSub.PlanName,
                    activeSub.TotalDays,
                    activeSub.RemainingDays,
                    activeSub.StartDate.ToString("yyyy-MM-dd"),
                    activeSub.EndDate.ToString("yyyy-MM-dd"),
                    activeSub.Status.ToString(),
                    activeSub.PricePaid,
                    activeSub.RemainingDays <= 3
                ) : null,
                TodayDelivery: todayDel != null ? new TodayDeliveryDto(
                    todayDel.Id,
                    todayDel.DeliveryDate.ToString("yyyy-MM-dd"),
                    todayDel.Status.ToString(),
                    todayDel.SchoolCrateLabel,
                    todayDel.CollectedAt,
                    todayDel.HubReceivedAt,
                    todayDel.HubSortedAt,
                    todayDel.DeliveredAtSchoolAt,
                    todayDel.NotesOrFailureReason
                ) : null
            );
        }).ToList();

        return Ok(result);
    }

    [HttpPost("students")]
    public async Task<ActionResult<StudentDto>> RegisterStudent([FromQuery] Guid parentId, [FromBody] RegisterStudentRequest request)
    {
        var school = await _context.Schools.FindAsync(request.SchoolId);
        if (school == null) return BadRequest(new { message = "Invalid SchoolId." });

        var area = await _context.Areas.FindAsync(request.AreaId);
        if (area == null) return BadRequest(new { message = "Invalid AreaId." });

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
        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        return Ok(new StudentDto(
            student.Id,
            student.FullName,
            school.Id,
            school.Name,
            school.Code,
            area.Id,
            area.Name,
            student.GradeSection,
            student.RollNumber,
            student.HomeAddress,
            student.Landmark,
            student.QrCodeToken,
            student.IsActive,
            new SubscriptionDto(
                sub.Id,
                sub.StudentId,
                sub.PlanName,
                sub.TotalDays,
                sub.RemainingDays,
                sub.StartDate.ToString("yyyy-MM-dd"),
                sub.EndDate.ToString("yyyy-MM-dd"),
                sub.Status.ToString(),
                sub.PricePaid,
                false
            ),
            null
        ));
    }

    [HttpPost("absence")]
    public async Task<IActionResult> MarkAbsence([FromBody] MarkAbsenceRequest request)
    {
        if (!DateOnly.TryParse(request.AbsenceDate, out var date))
        {
            return BadRequest(new { message = "Invalid date format. Use YYYY-MM-DD." });
        }

        var existing = await _context.StudentAbsences
            .FirstOrDefaultAsync(a => a.StudentId == request.StudentId && a.AbsenceDate == date);

        if (existing == null)
        {
            _context.StudentAbsences.Add(new StudentAbsence
            {
                Id = Guid.NewGuid(),
                StudentId = request.StudentId,
                AbsenceDate = date,
                Reason = request.Reason ?? "Parent marked absent/holiday"
            });
        }

        // Also if a delivery was already scheduled for today, mark it as AbsentByParent so rider won't visit!
        var delivery = await _context.DailyDeliveries
            .FirstOrDefaultAsync(d => d.StudentId == request.StudentId && d.DeliveryDate == date);

        if (delivery != null && delivery.Status == DailyTiffinStatus.Scheduled)
        {
            delivery.Status = DailyTiffinStatus.AbsentByParent;
            delivery.NotesOrFailureReason = request.Reason ?? "Parent marked absent before morning cutoff";
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = "Absence/Holiday marked successfully. Tiffin will not be collected, saving meal credit." });
    }

    [HttpPost("renew-subscription")]
    public async Task<IActionResult> RenewSubscription([FromBody] RenewSubscriptionRequest request)
    {
        var student = await _context.Students
            .Include(s => s.Subscriptions)
            .FirstOrDefaultAsync(s => s.Id == request.StudentId);

        if (student == null) return NotFound(new { message = "Student not found." });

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
        _context.PaymentRecords.Add(payment);

        await _context.SaveChangesAsync();
        return Ok(new { message = "Subscription renewed successfully!" });
    }

    [HttpGet("qr-badge/{studentId}")]
    public async Task<IActionResult> GetQrBadge(Guid studentId)
    {
        var student = await _context.Students
            .Include(s => s.School)
            .FirstOrDefaultAsync(s => s.Id == studentId);

        if (student == null) return NotFound();

        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeData = qrGenerator.CreateQrCode(student.QrCodeToken, QRCodeGenerator.ECCLevel.Q);
        var pngByteQrCode = new PngByteQRCode(qrCodeData);
        var qrCodeBytes = pngByteQrCode.GetGraphic(20);

        return File(qrCodeBytes, "image/png");
    }
}
