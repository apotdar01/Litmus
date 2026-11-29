namespace TiffinService.BusinessEntities.DTOs;

public record LoginRequest(string PhoneNumber, string Password);

public record RegisterParentRequest(
    string PhoneNumber,
    string FullName,
    string Email,
    string Password,
    string? AlternatePhone
);

public record RegisterRiderRequest(
    string PhoneNumber,
    string FullName,
    string Email,
    string Password,
    string? VehicleNumber,
    string? DrivingLicenseNumber,
    Guid? PreferredCityId,
    int RiderType = 3 // DualRole default
);

public record AuthResponse(
    Guid UserId,
    string FullName,
    string PhoneNumber,
    string Role,
    string Token,
    Guid? ProfileId
);

public record UserDto(
    Guid Id,
    string PhoneNumber,
    string FullName,
    string Email,
    string Role,
    bool IsActive
);
