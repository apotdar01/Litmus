using TiffinService.BusinessEntities.DTOs;
using TiffinService.BusinessEntities.Mappings;
using TiffinService.BusinessLogicLayer.Interfaces;
using TiffinService.DataEntities;
using TiffinService.DataEntities.Entities;
using TiffinService.RepositoryLayer.Interfaces;

namespace TiffinService.BusinessLogicLayer.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;

    public AuthService(IUnitOfWork unitOfWork, ITokenService tokenService)
    {
        _unitOfWork = unitOfWork;
        _tokenService = tokenService;
    }

    public async Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByPhoneWithProfilesAsync(request.PhoneNumber, cancellationToken);
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return ServiceResult<AuthResponse>.Unauthorized("Invalid phone number or password.");
        }

        Guid? profileId = user.Role switch
        {
            UserRole.Parent => user.ParentProfile?.Id,
            UserRole.Rider => user.RiderProfile?.Id,
            _ => null
        };

        var token = _tokenService.GenerateJwtToken(user, profileId);
        return ServiceResult<AuthResponse>.Ok(user.ToAuthResponse(token, profileId));
    }

    public async Task<ServiceResult<AuthResponse>> RegisterParentAsync(RegisterParentRequest request, CancellationToken cancellationToken = default)
    {
        if (await _unitOfWork.Users.PhoneExistsAsync(request.PhoneNumber, cancellationToken))
        {
            return ServiceResult<AuthResponse>.BadRequest("Phone number is already registered.");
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

        await _unitOfWork.Users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var token = _tokenService.GenerateJwtToken(user, parentProfile.Id);
        return ServiceResult<AuthResponse>.Ok(user.ToAuthResponse(token, parentProfile.Id));
    }

    public async Task<ServiceResult<AuthResponse>> RegisterRiderAsync(RegisterRiderRequest request, CancellationToken cancellationToken = default)
    {
        if (await _unitOfWork.Users.PhoneExistsAsync(request.PhoneNumber, cancellationToken))
        {
            return ServiceResult<AuthResponse>.BadRequest("Phone number is already registered.");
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

        await _unitOfWork.Users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var token = _tokenService.GenerateJwtToken(user, riderProfile.Id);
        return ServiceResult<AuthResponse>.Ok(user.ToAuthResponse(token, riderProfile.Id));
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
}
