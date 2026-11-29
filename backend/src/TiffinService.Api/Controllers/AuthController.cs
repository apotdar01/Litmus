using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        return this.ToActionResult(result);
    }

    [HttpPost("register-parent")]
    public async Task<ActionResult<AuthResponse>> RegisterParent([FromBody] RegisterParentRequest request)
    {
        var result = await _authService.RegisterParentAsync(request);
        return this.ToActionResult(result);
    }

    [HttpPost("register-rider")]
    public async Task<ActionResult<AuthResponse>> RegisterRider([FromBody] RegisterRiderRequest request)
    {
        var result = await _authService.RegisterRiderAsync(request);
        return this.ToActionResult(result);
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> GetMe()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var result = await _authService.GetMeAsync(userId);
        return this.ToActionResult(result);
    }
}
