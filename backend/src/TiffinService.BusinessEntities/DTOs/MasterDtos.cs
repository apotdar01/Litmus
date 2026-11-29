namespace TiffinService.BusinessEntities.DTOs;

public record CityDto(Guid Id, string Name, string State, int AreaCount, int SchoolCount);
public record CreateCityRequest(string Name, string State);

public record AreaDto(Guid Id, string Name, string? PostalCode, Guid CityId, string CityName, int StudentCount);
public record CreateAreaRequest(string Name, string? PostalCode, Guid CityId);

public record SchoolDto(
    Guid Id,
    string Name,
    string Code,
    Guid CityId,
    string CityName,
    string Address,
    string ContactPerson,
    string ContactPhone,
    string DropLocation,
    string LunchStartTime,
    string LunchEndTime,
    int StudentCount
);

public record CreateSchoolRequest(
    string Name,
    string Code,
    Guid CityId,
    string Address,
    string ContactPerson,
    string ContactPhone,
    string DropLocation,
    string LunchStartTime,
    string LunchEndTime
);

public record HubDto(
    Guid Id,
    string Name,
    string Code,
    Guid CityId,
    string CityName,
    string Address,
    string InchargeName,
    string InchargePhone
);

public record CreateHubRequest(
    string Name,
    string Code,
    Guid CityId,
    string Address,
    string InchargeName,
    string InchargePhone
);
