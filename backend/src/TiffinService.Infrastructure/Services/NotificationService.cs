using Microsoft.Extensions.Logging;
using TiffinService.Application.Interfaces;
using TiffinService.Domain.Entities;

namespace TiffinService.Infrastructure.Services;

public class NotificationService : INotificationService
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(IApplicationDbContext context, ILogger<NotificationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SendLowBalanceAlertAsync(Guid subscriptionId, string parentPhone, string studentName, int remainingDays)
    {
        var msg = $"Reminder: Only {remainingDays} tiffin(s) remaining for {studentName}. Please renew your monthly subscription to ensure uninterrupted school delivery.";
        _logger.LogInformation("[SMS/WhatsApp Notification] To {Phone}: {Message}", parentPhone, msg);

        var log = new AuditNotificationLog
        {
            Id = Guid.NewGuid(),
            RecipientPhone = parentPhone,
            Title = "Low Tiffin Balance Alert",
            Message = msg,
            Type = "LowBalanceAlert",
            SentAt = DateTime.UtcNow
        };

        _context.AuditNotificationLogs.Add(log);
        await _context.SaveChangesAsync();
    }

    public async Task SendDeliveryUpdateAsync(Guid studentId, string status, string message)
    {
        _logger.LogInformation("[Push Notification] Student {StudentId} Status {Status}: {Message}", studentId, status, message);

        var log = new AuditNotificationLog
        {
            Id = Guid.NewGuid(),
            Title = $"Tiffin Status: {status}",
            Message = message,
            Type = "DeliveryStatusUpdate",
            SentAt = DateTime.UtcNow
        };

        _context.AuditNotificationLogs.Add(log);
        await _context.SaveChangesAsync();
    }
}
