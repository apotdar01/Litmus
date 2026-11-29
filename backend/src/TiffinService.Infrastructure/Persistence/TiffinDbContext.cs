using Microsoft.EntityFrameworkCore;
using TiffinService.Application.Interfaces;
using TiffinService.Domain.Entities;

namespace TiffinService.Infrastructure.Persistence;

public class TiffinDbContext : DbContext, IApplicationDbContext
{
    public TiffinDbContext(DbContextOptions<TiffinDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<ParentProfile> ParentProfiles => Set<ParentProfile>();
    public DbSet<RiderProfile> RiderProfiles => Set<RiderProfile>();
    public DbSet<RiderArea> RiderAreas => Set<RiderArea>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Area> Areas => Set<Area>();
    public DbSet<School> Schools => Set<School>();
    public DbSet<Hub> Hubs => Set<Hub>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<StudentAbsence> StudentAbsences => Set<StudentAbsence>();
    public DbSet<PaymentRecord> PaymentRecords => Set<PaymentRecord>();
    public DbSet<DailyDelivery> DailyDeliveries => Set<DailyDelivery>();
    public DbSet<AuditNotificationLog> AuditNotificationLogs => Set<AuditNotificationLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User indexes
        modelBuilder.Entity<User>()
            .HasIndex(u => u.PhoneNumber)
            .IsUnique();

        // Student indexes
        modelBuilder.Entity<Student>()
            .HasIndex(s => s.QrCodeToken)
            .IsUnique();

        // Daily delivery unique per student and date
        modelBuilder.Entity<DailyDelivery>()
            .HasIndex(d => new { d.DeliveryDate, d.StudentId })
            .IsUnique();

        // Rider area assignment unique
        modelBuilder.Entity<RiderArea>()
            .HasIndex(ra => new { ra.RiderId, ra.AreaId })
            .IsUnique();

        // Relationships
        modelBuilder.Entity<Student>()
            .HasOne(s => s.School)
            .WithMany(sc => sc.Students)
            .HasForeignKey(s => s.SchoolId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Student>()
            .HasOne(s => s.Area)
            .WithMany(a => a.Students)
            .HasForeignKey(s => s.AreaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DailyDelivery>()
            .HasOne(d => d.CollectionRider)
            .WithMany(r => r.AssignedPickups)
            .HasForeignKey(d => d.CollectionRiderId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<DailyDelivery>()
            .HasOne(d => d.DeliveryRider)
            .WithMany(r => r.AssignedSchoolDeliveries)
            .HasForeignKey(d => d.DeliveryRiderId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
