using Microsoft.EntityFrameworkCore;
using TiffinService.Domain.Entities;

namespace TiffinService.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<ParentProfile> ParentProfiles { get; }
    DbSet<RiderProfile> RiderProfiles { get; }
    DbSet<RiderArea> RiderAreas { get; }
    DbSet<City> Cities { get; }
    DbSet<Area> Areas { get; }
    DbSet<School> Schools { get; }
    DbSet<Hub> Hubs { get; }
    DbSet<Student> Students { get; }
    DbSet<Subscription> Subscriptions { get; }
    DbSet<StudentAbsence> StudentAbsences { get; }
    DbSet<PaymentRecord> PaymentRecords { get; }
    DbSet<DailyDelivery> DailyDeliveries { get; }
    DbSet<AuditNotificationLog> AuditNotificationLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
