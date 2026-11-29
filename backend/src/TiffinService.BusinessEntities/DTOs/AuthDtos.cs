namespace TiffinService.BusinessEntities.DTOs;

public record UserDto(
    Guid Id,
    string? EntraObjectId,
    string PhoneNumber,
    string FullName,
    string Email,
    string Role,
    bool IsActive
);
