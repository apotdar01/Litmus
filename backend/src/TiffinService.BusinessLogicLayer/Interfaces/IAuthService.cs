using System.Security.Claims;
using TiffinService.BusinessEntities.DTOs;

namespace TiffinService.BusinessLogicLayer.Interfaces;

public interface IAuthService
{
    Task<ServiceResult<UserDto>> ResolveOrProvisionEntraUserAsync(ClaimsPrincipal principal, CancellationToken cancellationToken = default);
    Task<ServiceResult<UserDto>> GetMeAsync(Guid userId, CancellationToken cancellationToken = default);
}
