using Microsoft.EntityFrameworkCore;
using TiffinService.DataEntities.Context;
using TiffinService.DataEntities.Entities;
using TiffinService.RepositoryLayer.Interfaces;

namespace TiffinService.RepositoryLayer.Repositories;

public class RiderRepository : Repository<RiderProfile>, IRiderRepository
{
    public RiderRepository(TiffinDbContext context) : base(context) { }

    public Task<List<RiderProfile>> GetAllWithUserAndAreasAsync(CancellationToken cancellationToken = default)
        => DbSet
            .Include(r => r.User)
            .Include(r => r.AssignedAreas)
                .ThenInclude(ra => ra.Area)
                    .ThenInclude(a => a.City)
            .ToListAsync(cancellationToken);

    public Task<List<RiderArea>> GetRiderAreasAsync(Guid riderId, CancellationToken cancellationToken = default)
        => Context.RiderAreas
            .Where(ra => ra.RiderId == riderId)
            .ToListAsync(cancellationToken);

    public Task<List<Guid>> GetAssignedAreaIdsAsync(Guid riderId, CancellationToken cancellationToken = default)
        => Context.RiderAreas
            .Where(ra => ra.RiderId == riderId)
            .Select(ra => ra.AreaId)
            .ToListAsync(cancellationToken);

    public async Task AddRiderAreaAsync(RiderArea riderArea, CancellationToken cancellationToken = default)
        => await Context.RiderAreas.AddAsync(riderArea, cancellationToken);

    public void RemoveRiderAreas(IEnumerable<RiderArea> riderAreas)
        => Context.RiderAreas.RemoveRange(riderAreas);
}
