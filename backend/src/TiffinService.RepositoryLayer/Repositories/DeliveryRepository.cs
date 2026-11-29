using Microsoft.EntityFrameworkCore;
using TiffinService.DataEntities;
using TiffinService.DataEntities.Context;
using TiffinService.DataEntities.Entities;
using TiffinService.RepositoryLayer.Interfaces;

namespace TiffinService.RepositoryLayer.Repositories;

public class DeliveryRepository : Repository<DailyDelivery>, IDeliveryRepository
{
    public DeliveryRepository(TiffinDbContext context) : base(context) { }

    public Task<List<Guid>> GetExistingDeliveryStudentIdsForDateAsync(DateOnly date, CancellationToken cancellationToken = default)
        => DbSet
            .Where(d => d.DeliveryDate == date)
            .Select(d => d.StudentId)
            .ToListAsync(cancellationToken);

    public Task<List<DailyDelivery>> GetRiderPickupManifestAsync(List<Guid> areaIds, DateOnly date, CancellationToken cancellationToken = default)
        => DbSet
            .Include(d => d.Student)
                .ThenInclude(s => s.School)
            .Include(d => d.Student)
                .ThenInclude(s => s.Parent)
                    .ThenInclude(p => p.User)
            .Where(d => d.DeliveryDate == date &&
                        areaIds.Contains(d.Student.AreaId) &&
                        d.Status != DailyTiffinStatus.AbsentByParent)
            .ToListAsync(cancellationToken);

    public Task<DailyDelivery?> GetForStudentAndDateAsync(Guid studentId, DateOnly date, CancellationToken cancellationToken = default)
        => DbSet.FirstOrDefaultAsync(d => d.StudentId == studentId && d.DeliveryDate == date, cancellationToken);

    public Task<List<DailyDelivery>> GetByIdsAsync(List<Guid> ids, CancellationToken cancellationToken = default)
        => DbSet.Where(d => ids.Contains(d.Id)).ToListAsync(cancellationToken);

    public Task<List<DailyDelivery>> GetByDateAsync(DateOnly date, bool includeStudentAndSchool = false, CancellationToken cancellationToken = default)
    {
        var query = DbSet.Where(d => d.DeliveryDate == date);
        if (includeStudentAndSchool)
        {
            query = query
                .Include(d => d.Student)
                    .ThenInclude(s => s.School);
        }

        return query.ToListAsync(cancellationToken);
    }

    public Task<List<DailyDelivery>> GetReadyForSchoolDispatchAsync(DateOnly date, CancellationToken cancellationToken = default)
        => DbSet
            .Include(d => d.Student)
                .ThenInclude(s => s.School)
            .Where(d => d.DeliveryDate == date &&
                       (d.Status == DailyTiffinStatus.SortedForSchool || d.Status == DailyTiffinStatus.OutForSchoolDelivery))
            .ToListAsync(cancellationToken);

    public Task<List<DailyDelivery>> GetReadyForSchoolDeliveryAsync(Guid schoolId, DateOnly date, CancellationToken cancellationToken = default)
        => DbSet
            .Include(d => d.Student)
                .ThenInclude(s => s.School)
            .Where(d => d.DeliveryDate == date &&
                        d.Student.SchoolId == schoolId &&
                        (d.Status == DailyTiffinStatus.SortedForSchool || d.Status == DailyTiffinStatus.OutForSchoolDelivery))
            .ToListAsync(cancellationToken);

    public Task<int> CountSortedForSchoolAsync(Guid schoolId, DateOnly date, CancellationToken cancellationToken = default)
        => DbSet
            .Include(d => d.Student)
            .CountAsync(d => d.DeliveryDate == date &&
                             d.Student.SchoolId == schoolId &&
                             d.Status == DailyTiffinStatus.SortedForSchool, cancellationToken);
}
