using TiffinService.BusinessEntities.DTOs;
using TiffinService.DataEntities.Entities;

namespace TiffinService.BusinessEntities.Mappings;

public static class MasterMappings
{
    public static CityDto ToDto(this City city) => new(
        city.Id,
        city.Name,
        city.State,
        city.Areas.Count,
        city.Schools.Count
    );

    public static AreaDto ToDto(this Area area, string? cityNameOverride = null) => new(
        area.Id,
        area.Name,
        area.PostalCode,
        area.CityId,
        cityNameOverride ?? area.City?.Name ?? string.Empty,
        area.Students.Count
    );

    public static SchoolDto ToDto(this School school, string? cityNameOverride = null) => new(
        school.Id,
        school.Name,
        school.Code,
        school.CityId,
        cityNameOverride ?? school.City?.Name ?? string.Empty,
        school.Address,
        school.ContactPerson,
        school.ContactPhone,
        school.DropLocation,
        school.LunchStartTime.ToString("HH:mm"),
        school.LunchEndTime.ToString("HH:mm"),
        school.Students.Count
    );

    public static HubDto ToDto(this Hub hub, string? cityNameOverride = null) => new(
        hub.Id,
        hub.Name,
        hub.Code,
        hub.CityId,
        cityNameOverride ?? hub.City?.Name ?? string.Empty,
        hub.Address,
        hub.InchargeName,
        hub.InchargePhone
    );
}
