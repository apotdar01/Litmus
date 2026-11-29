using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using TiffinService.BusinessEntities.DTOs;
using TiffinService.BusinessLogicLayer.Interfaces;

namespace TiffinService.Api.Auth;

/// <summary>
/// Enriches authenticated Microsoft Entra ID principals with the local user ID and role.
/// </summary>
public class EntraClaimsTransformation : IClaimsTransformation
{
    public const string LocalUserIdClaimType = "tiffin_user_id";
    private readonly IAuthService _authService;

    public EntraClaimsTransformation(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity?.IsAuthenticated != true || principal.HasClaim(c => c.Type == LocalUserIdClaimType))
        {
            return principal;
        }

        var result = await _authService.ResolveOrProvisionEntraUserAsync(principal);
        if (result.StatusCode != ServiceStatusCode.Ok || result.Data == null)
        {
            return principal;
        }

        var identity = new ClaimsIdentity();
        identity.AddClaim(new Claim(LocalUserIdClaimType, result.Data.Id.ToString()));
        identity.AddClaim(new Claim(ClaimTypes.Role, result.Data.Role));

        var clone = principal.Clone();
        clone.AddIdentity(identity);
        return clone;
    }
}
