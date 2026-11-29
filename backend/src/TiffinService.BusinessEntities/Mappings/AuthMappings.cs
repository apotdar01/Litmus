using TiffinService.BusinessEntities.DTOs;
using TiffinService.DataEntities.Entities;

namespace TiffinService.BusinessEntities.Mappings;

public static class AuthMappings
{
    public static UserDto ToDto(this User user) => new(
        Id: user.Id,
        PhoneNumber: user.PhoneNumber,
        FullName: user.FullName,
        Email: user.Email,
        Role: user.Role.ToString(),
        IsActive: user.IsActive
    );

    public static AuthResponse ToAuthResponse(this User user, string token, Guid? profileId) => new(
        UserId: user.Id,
        FullName: user.FullName,
        PhoneNumber: user.PhoneNumber,
        Role: user.Role.ToString(),
        Token: token,
        ProfileId: profileId
    );
}
