using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiffinService.Application.DTOs;
using TiffinService.Application.Interfaces;
using TiffinService.Domain;
using TiffinService.Domain.Entities;

namespace TiffinService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly ITokenService _tokenService;

    public AuthController(IApplicationDbContext context, ITokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        var user = await _context.Users
            .Include(u => u.ParentProfile)
            .Include(u => u.RiderProfile)
            .FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized(new { message = "Invalid phone number or password." });
        }

        Guid? profileId = user.Role switch
        {
            UserRole.Parent => user.ParentProfile?.Id,
            UserRole.Rider => user.RiderProfile?.Id,
            _ => null
        };

        var token = _tokenService.GenerateJwtToken(user, profileId);

        return Ok(new AuthResponse(
            UserId: user.Id,
            FullName: user.FullName,
            PhoneNumber: user.PhoneNumber,
            Role: user.Role.ToString(),
            Token: token,
            ProfileId: profileId
        ));
    }

    [HttpPost("register-parent")]
    public async Task<ActionResult<AuthResponse>> RegisterParent([FromBody] RegisterParentRequest request)
    {
        if (await _context.Users.AnyAsync(u => u.PhoneNumber == request.PhoneNumber))
        {
            return BadRequest(new { message = "Phone number is already registered." });
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            PhoneNumber = request.PhoneNumber,
            FullName = request.FullName,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = UserRole.Parent,
            IsActive = true
        };

        var parentProfile = new ParentProfile
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            AlternatePhone = request.AlternatePhone
        };
        user.ParentProfile = parentProfile;

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var token = _tokenService.GenerateJwtToken(user, parentProfile.Id);

        return Ok(new AuthResponse(
            UserId: user.Id,
            FullName: user.FullName,
            PhoneNumber: user.PhoneNumber,
            Role: user.Role.ToString(),
            Token: token,
            ProfileId: parentProfile.Id
        ));
    }

    [HttpPost("register-rider")]
    public async Task<ActionResult<AuthResponse>> RegisterRider([FromBody] RegisterRiderRequest request)
    {
        if (await _context.Users.AnyAsync(u => u.PhoneNumber == request.PhoneNumber))
        {
            return BadRequest(new { message = "Phone number is already registered." });
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            PhoneNumber = request.PhoneNumber,
            FullName = request.FullName,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = UserRole.Rider,
            IsActive = true
        };

        var riderProfile = new RiderProfile
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            RiderType = (RiderType)request.RiderType,
            VehicleNumber = request.VehicleNumber,
            DrivingLicenseNumber = request.DrivingLicenseNumber,
            PreferredCityId = request.PreferredCityId,
            IsAvailable = true
        };
        user.RiderProfile = riderProfile;

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var token = _tokenService.GenerateJwtToken(user, riderProfile.Id);

        return Ok(new AuthResponse(
            UserId: user.Id,
            FullName: user.FullName,
            PhoneNumber: user.PhoneNumber,
            Role: user.Role.ToString(),
            Token: token,
            ProfileId: riderProfile.Id
        ));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> GetMe()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var user = await _context.Users.FindAsync(userId);
        if (user == null) return NotFound();

        return Ok(new UserDto(
            Id: user.Id,
            PhoneNumber: user.PhoneNumber,
            FullName: user.FullName,
            Email: user.Email,
            Role: user.Role.ToString(),
            IsActive: user.IsActive
        ));
    }
}
