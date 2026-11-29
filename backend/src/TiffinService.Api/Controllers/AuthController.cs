using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiffinService.Api.Auth;
using TiffinService.BusinessEntities.DTOs;
using TiffinService.BusinessLogicLayer.Interfaces;

namespace TiffinService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> GetMe()
    {
        var localIdStr = User.FindFirstValue(EntraClaimsTransformation.LocalUserIdClaimType);
        if (Guid.TryParse(localIdStr, out var userId))
        {
            var result = await _authService.GetMeAsync(userId);
            return this.ToActionResult(result);
        }

        var resolved = await _authService.ResolveOrProvisionEntraUserAsync(User);
        return this.ToActionResult(resolved);
    }
}
