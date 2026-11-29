namespace TiffinService.RepositoryLayer.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    IMasterRepository Master { get; }
    IStudentRepository Students { get; }
    ISubscriptionRepository Subscriptions { get; }
    IRiderRepository Riders { get; }
    IDeliveryRepository Deliveries { get; }
    IAuditNotificationRepository AuditNotifications { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
