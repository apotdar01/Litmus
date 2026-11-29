using Microsoft.EntityFrameworkCore;
using TiffinService.DataEntities.Context;
using TiffinService.DataEntities.Entities;
using TiffinService.RepositoryLayer.Interfaces;

namespace TiffinService.RepositoryLayer.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(TiffinDbContext context) : base(context) { }

    public Task<User?> GetByEntraObjectIdAsync(string entraObjectId, CancellationToken cancellationToken = default)
        => DbSet
            .Include(u => u.ParentProfile)
            .Include(u => u.RiderProfile)
            .FirstOrDefaultAsync(u => u.EntraObjectId == entraObjectId, cancellationToken);

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => DbSet
            .Include(u => u.ParentProfile)
            .Include(u => u.RiderProfile)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower(), cancellationToken);

    public Task<User?> GetByPhoneWithProfilesAsync(string phoneNumber, CancellationToken cancellationToken = default)
        => DbSet
            .Include(u => u.ParentProfile)
            .Include(u => u.RiderProfile)
            .FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber, cancellationToken);

    public Task<bool> PhoneExistsAsync(string phoneNumber, CancellationToken cancellationToken = default)
        => DbSet.AnyAsync(u => u.PhoneNumber == phoneNumber, cancellationToken);

    public Task<User?> GetByParentIdAsync(Guid parentId, CancellationToken cancellationToken = default)
        => DbSet
            .Where(u => u.ParentProfile != null && u.ParentProfile.Id == parentId)
            .FirstOrDefaultAsync(cancellationToken);
}
