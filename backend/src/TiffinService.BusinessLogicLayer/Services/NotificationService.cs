using Microsoft.Extensions.Logging;
using TiffinService.BusinessLogicLayer.Interfaces;
using TiffinService.DataEntities.Entities;
using TiffinService.RepositoryLayer.Interfaces;

namespace TiffinService.BusinessLogicLayer.Services;

public class NotificationService : INotificationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(IUnitOfWork unitOfWork, ILogger<NotificationService> logger)
    {
        _unitOfWork = unitOfWork;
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

        await _unitOfWork.AuditNotifications.AddAsync(log);
        await _unitOfWork.SaveChangesAsync();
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

        await _unitOfWork.AuditNotifications.AddAsync(log);
        await _unitOfWork.SaveChangesAsync();
    }
}
