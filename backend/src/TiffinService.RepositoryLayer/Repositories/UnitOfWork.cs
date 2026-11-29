using TiffinService.DataEntities.Context;
using TiffinService.RepositoryLayer.Interfaces;

namespace TiffinService.RepositoryLayer.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly TiffinDbContext _context;

    public UnitOfWork(TiffinDbContext context)
    {
        _context = context;
        Users = new UserRepository(context);
        Master = new MasterRepository(context);
        Students = new StudentRepository(context);
        Subscriptions = new SubscriptionRepository(context);
        Riders = new RiderRepository(context);
        Deliveries = new DeliveryRepository(context);
        AuditNotifications = new AuditNotificationRepository(context);
    }

    public IUserRepository Users { get; }
    public IMasterRepository Master { get; }
    public IStudentRepository Students { get; }
    public ISubscriptionRepository Subscriptions { get; }
    public IRiderRepository Riders { get; }
    public IDeliveryRepository Deliveries { get; }
    public IAuditNotificationRepository AuditNotifications { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
