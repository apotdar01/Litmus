using Microsoft.EntityFrameworkCore;
using TiffinService.DataEntities.Context;
using TiffinService.DataEntities.Entities;
using TiffinService.RepositoryLayer.Interfaces;

namespace TiffinService.RepositoryLayer.Repositories;

public class StudentRepository : Repository<Student>, IStudentRepository
{
    public StudentRepository(TiffinDbContext context) : base(context) { }

    public Task<List<Student>> GetStudentsForParentAsync(Guid parentId, DateOnly deliveryDate, CancellationToken cancellationToken = default)
        => DbSet
            .Include(s => s.School)
            .Include(s => s.Area)
            .Include(s => s.Subscriptions)
            .Include(s => s.Deliveries.Where(d => d.DeliveryDate == deliveryDate))
            .Where(s => s.ParentId == parentId)
            .ToListAsync(cancellationToken);

    public Task<Student?> GetWithSubscriptionsAsync(Guid studentId, CancellationToken cancellationToken = default)
        => DbSet
            .Include(s => s.Subscriptions)
            .FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);

    public Task<Student?> GetWithSchoolAsync(Guid studentId, CancellationToken cancellationToken = default)
        => DbSet
            .Include(s => s.School)
            .FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);

    public Task<Student?> GetByQrTokenAsync(string qrToken, bool includeSchool = false, CancellationToken cancellationToken = default)
    {
        var query = DbSet.AsQueryable();
        if (includeSchool)
            query = query.Include(s => s.School);

        return query.FirstOrDefaultAsync(s => s.QrCodeToken == qrToken, cancellationToken);
    }

    public Task<int> CountActiveAsync(CancellationToken cancellationToken = default)
        => DbSet.CountAsync(s => s.IsActive, cancellationToken);

    public Task<StudentAbsence?> GetAbsenceAsync(Guid studentId, DateOnly date, CancellationToken cancellationToken = default)
        => Context.StudentAbsences
            .FirstOrDefaultAsync(a => a.StudentId == studentId && a.AbsenceDate == date, cancellationToken);

    public Task<List<Guid>> GetAbsentStudentIdsForDateAsync(DateOnly date, CancellationToken cancellationToken = default)
        => Context.StudentAbsences
            .Where(a => a.AbsenceDate == date)
            .Select(a => a.StudentId)
            .Distinct()
            .ToListAsync(cancellationToken);

    public async Task AddAbsenceAsync(StudentAbsence absence, CancellationToken cancellationToken = default)
        => await Context.StudentAbsences.AddAsync(absence, cancellationToken);
}
