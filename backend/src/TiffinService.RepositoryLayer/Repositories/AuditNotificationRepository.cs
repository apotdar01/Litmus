using TiffinService.DataEntities.Context;
using TiffinService.DataEntities.Entities;
using TiffinService.RepositoryLayer.Interfaces;

namespace TiffinService.RepositoryLayer.Repositories;

public class AuditNotificationRepository : Repository<AuditNotificationLog>, IAuditNotificationRepository
{
    public AuditNotificationRepository(TiffinDbContext context) : base(context) { }
}
