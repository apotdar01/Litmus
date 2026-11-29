namespace TiffinService.BusinessLogicLayer.Interfaces;

public interface INotificationService
{
    Task SendLowBalanceAlertAsync(Guid subscriptionId, string parentPhone, string studentName, int remainingDays);
    Task SendDeliveryUpdateAsync(Guid studentId, string status, string message);
}
