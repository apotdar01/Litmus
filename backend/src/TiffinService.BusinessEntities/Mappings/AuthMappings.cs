using TiffinService.BusinessEntities.DTOs;
using TiffinService.DataEntities.Entities;

namespace TiffinService.BusinessEntities.Mappings;

public static class AuthMappings
{
    public static UserDto ToDto(this User user) => new(
        Id: user.Id,
        EntraObjectId: user.EntraObjectId,
        PhoneNumber: user.PhoneNumber,
        FullName: user.FullName,
        Email: user.Email,
        Role: user.Role.ToString(),
        IsActive: user.IsActive
    );
}
