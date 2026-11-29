using Microsoft.EntityFrameworkCore;
using TiffinService.DataEntities;
using TiffinService.DataEntities.Context;
using TiffinService.DataEntities.Entities;
using TiffinService.RepositoryLayer.Interfaces;

namespace TiffinService.RepositoryLayer.Repositories;

public class SubscriptionRepository : Repository<Subscription>, ISubscriptionRepository
{
    public SubscriptionRepository(TiffinDbContext context) : base(context) { }

    public Task<List<Subscription>> GetActiveSubscriptionsForDateAsync(DateOnly date, CancellationToken cancellationToken = default)
        => DbSet
            .Include(s => s.Student)
            .Where(s => s.Status == SubscriptionStatus.Active
                     && s.StartDate <= date
                     && s.EndDate >= date
                     && s.RemainingDays > 0)
            .ToListAsync(cancellationToken);

    public Task<Subscription?> GetActiveSubscriptionForStudentAsync(Guid studentId, CancellationToken cancellationToken = default)
        => DbSet.FirstOrDefaultAsync(s => s.StudentId == studentId && s.Status == SubscriptionStatus.Active, cancellationToken);

    public Task<int> CountExpiringSoonAsync(int thresholdDays = 3, CancellationToken cancellationToken = default)
        => DbSet.CountAsync(s => s.Status == SubscriptionStatus.Active && s.RemainingDays <= thresholdDays, cancellationToken);

    public async Task AddPaymentRecordAsync(PaymentRecord paymentRecord, CancellationToken cancellationToken = default)
        => await Context.PaymentRecords.AddAsync(paymentRecord, cancellationToken);
}
