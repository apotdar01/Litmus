using System.Security.Claims;
using TiffinService.BusinessEntities.DTOs;
using TiffinService.BusinessEntities.Mappings;
using TiffinService.BusinessLogicLayer.Interfaces;
using TiffinService.DataEntities;
using TiffinService.DataEntities.Entities;
using TiffinService.RepositoryLayer.Interfaces;

namespace TiffinService.BusinessLogicLayer.Services;

public class AuthService : IAuthService
{
    private const string EntraOidClaimType = "http://schemas.microsoft.com/identity/claims/objectidentifier";
    private readonly IUnitOfWork _unitOfWork;

    public AuthService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ServiceResult<UserDto>> ResolveOrProvisionEntraUserAsync(
        ClaimsPrincipal principal,
        CancellationToken cancellationToken = default)
    {
        var entraOid = principal.FindFirst(EntraOidClaimType)?.Value
            ?? principal.FindFirst("oid")?.Value;

        if (string.IsNullOrWhiteSpace(entraOid))
        {
            return ServiceResult<UserDto>.Unauthorized("Entra Object ID (oid) claim is missing.");
        }

        var email = principal.FindFirst("preferred_username")?.Value
            ?? principal.FindFirst(ClaimTypes.Email)?.Value
            ?? principal.FindFirst("email")?.Value
            ?? string.Empty;

        var fullName = principal.FindFirst("name")?.Value
            ?? principal.FindFirst(ClaimTypes.Name)?.Value
            ?? (string.IsNullOrWhiteSpace(email) ? "Entra User" : email);

        var resolvedRole = ResolveRoleFromClaims(principal);

        var user = await _unitOfWork.Users.GetByEntraObjectIdAsync(entraOid, cancellationToken);
        if (user == null && !string.IsNullOrWhiteSpace(email))
        {
            user = await _unitOfWork.Users.GetByEmailAsync(email, cancellationToken);
        }

        if (user == null)
        {
            user = new User
            {
                Id = Guid.NewGuid(),
                EntraObjectId = entraOid,
                Email = email,
                FullName = fullName,
                PhoneNumber = string.Empty,
                PasswordHash = string.Empty,
                Role = resolvedRole,
                IsActive = true
            };

            await _unitOfWork.Users.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        else
        {
            var changed = false;
            if (user.EntraObjectId != entraOid)
            {
                user.EntraObjectId = entraOid;
                changed = true;
            }
            if (!string.IsNullOrWhiteSpace(email) && user.Email != email)
            {
                user.Email = email;
                changed = true;
            }
            if (!string.IsNullOrWhiteSpace(fullName) && user.FullName != fullName)
            {
                user.FullName = fullName;
                changed = true;
            }
            if (HasExplicitRoleClaim(principal) && user.Role != resolvedRole)
            {
                user.Role = resolvedRole;
                changed = true;
            }

            if (changed)
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }

        if (!user.IsActive)
        {
            return ServiceResult<UserDto>.Unauthorized("User account is deactivated.");
        }

        return ServiceResult<UserDto>.Ok(user.ToDto());
    }

    public async Task<ServiceResult<UserDto>> GetMeAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            return ServiceResult<UserDto>.NotFound("User not found.");
        }

        return ServiceResult<UserDto>.Ok(user.ToDto());
    }

    private static bool HasExplicitRoleClaim(ClaimsPrincipal principal)
        => principal.Claims.Any(c => c.Type == ClaimTypes.Role || c.Type == "roles");

    private static UserRole ResolveRoleFromClaims(ClaimsPrincipal principal)
    {
        var roleValues = principal.Claims
            .Where(c => c.Type == ClaimTypes.Role || c.Type == "roles")
            .Select(c => c.Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (roleValues.Contains(nameof(UserRole.Admin))) return UserRole.Admin;
        if (roleValues.Contains(nameof(UserRole.HubOperator))) return UserRole.HubOperator;
        if (roleValues.Contains(nameof(UserRole.Rider))) return UserRole.Rider;
        if (roleValues.Contains(nameof(UserRole.Parent))) return UserRole.Parent;

        return UserRole.HubOperator;
    }
}
