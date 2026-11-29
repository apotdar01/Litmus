using Microsoft.EntityFrameworkCore;
using TiffinService.DataEntities.Context;
using TiffinService.DataEntities.Entities;
using TiffinService.RepositoryLayer.Interfaces;

namespace TiffinService.RepositoryLayer.Repositories;

public class MasterRepository : IMasterRepository
{
    private readonly TiffinDbContext _context;

    public MasterRepository(TiffinDbContext context)
    {
        _context = context;
    }

    public Task<List<City>> GetCitiesWithCountsAsync(CancellationToken cancellationToken = default)
        => _context.Cities
            .Include(c => c.Areas)
            .Include(c => c.Schools)
            .ToListAsync(cancellationToken);

    public async Task<City?> GetCityByIdAsync(Guid cityId, CancellationToken cancellationToken = default)
        => await _context.Cities.FindAsync([cityId], cancellationToken);

    public async Task AddCityAsync(City city, CancellationToken cancellationToken = default)
        => await _context.Cities.AddAsync(city, cancellationToken);

    public Task<List<Area>> GetAreasWithCityAndStudentsAsync(Guid? cityId, CancellationToken cancellationToken = default)
    {
        var query = _context.Areas
            .Include(a => a.City)
            .Include(a => a.Students)
            .AsQueryable();

        if (cityId.HasValue)
            query = query.Where(a => a.CityId == cityId.Value);

        return query.ToListAsync(cancellationToken);
    }

    public async Task<Area?> GetAreaByIdAsync(Guid areaId, CancellationToken cancellationToken = default)
        => await _context.Areas.FindAsync([areaId], cancellationToken);

    public async Task AddAreaAsync(Area area, CancellationToken cancellationToken = default)
        => await _context.Areas.AddAsync(area, cancellationToken);

    public Task<List<School>> GetSchoolsWithCityAndStudentsAsync(Guid? cityId, CancellationToken cancellationToken = default)
    {
        var query = _context.Schools
            .Include(s => s.City)
            .Include(s => s.Students)
            .AsQueryable();

        if (cityId.HasValue)
            query = query.Where(s => s.CityId == cityId.Value);

        return query.ToListAsync(cancellationToken);
    }

    public async Task<School?> GetSchoolByIdAsync(Guid schoolId, CancellationToken cancellationToken = default)
        => await _context.Schools.FindAsync([schoolId], cancellationToken);

    public async Task AddSchoolAsync(School school, CancellationToken cancellationToken = default)
        => await _context.Schools.AddAsync(school, cancellationToken);

    public Task<List<Hub>> GetHubsWithCityAsync(Guid? cityId, CancellationToken cancellationToken = default)
    {
        var query = _context.Hubs
            .Include(h => h.City)
            .AsQueryable();

        if (cityId.HasValue)
            query = query.Where(h => h.CityId == cityId.Value);

        return query.ToListAsync(cancellationToken);
    }

    public async Task AddHubAsync(Hub hub, CancellationToken cancellationToken = default)
        => await _context.Hubs.AddAsync(hub, cancellationToken);
}
