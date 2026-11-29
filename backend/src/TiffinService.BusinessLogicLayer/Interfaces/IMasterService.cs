using TiffinService.BusinessEntities.DTOs;

namespace TiffinService.BusinessLogicLayer.Interfaces;

public interface IMasterService
{
    Task<List<CityDto>> GetCitiesAsync(CancellationToken cancellationToken = default);
    Task<CityDto> CreateCityAsync(CreateCityRequest request, CancellationToken cancellationToken = default);
    Task<List<AreaDto>> GetAreasAsync(Guid? cityId, CancellationToken cancellationToken = default);
    Task<ServiceResult<AreaDto>> CreateAreaAsync(CreateAreaRequest request, CancellationToken cancellationToken = default);
    Task<List<SchoolDto>> GetSchoolsAsync(Guid? cityId, CancellationToken cancellationToken = default);
    Task<ServiceResult<SchoolDto>> CreateSchoolAsync(CreateSchoolRequest request, CancellationToken cancellationToken = default);
    Task<List<HubDto>> GetHubsAsync(Guid? cityId, CancellationToken cancellationToken = default);
    Task<ServiceResult<HubDto>> CreateHubAsync(CreateHubRequest request, CancellationToken cancellationToken = default);
}
