using TiffinService.BusinessEntities.DTOs;
using TiffinService.BusinessEntities.Mappings;
using TiffinService.BusinessLogicLayer.Interfaces;
using TiffinService.DataEntities.Entities;
using TiffinService.RepositoryLayer.Interfaces;

namespace TiffinService.BusinessLogicLayer.Services;

public class MasterService : IMasterService
{
    private readonly IUnitOfWork _unitOfWork;

    public MasterService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<CityDto>> GetCitiesAsync(CancellationToken cancellationToken = default)
    {
        var cities = await _unitOfWork.Master.GetCitiesWithCountsAsync(cancellationToken);
        return cities.Select(c => c.ToDto()).ToList();
    }

    public async Task<CityDto> CreateCityAsync(CreateCityRequest request, CancellationToken cancellationToken = default)
    {
        var city = new City
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            State = request.State
        };

        await _unitOfWork.Master.AddCityAsync(city, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return city.ToDto();
    }

    public async Task<List<AreaDto>> GetAreasAsync(Guid? cityId, CancellationToken cancellationToken = default)
    {
        var areas = await _unitOfWork.Master.GetAreasWithCityAndStudentsAsync(cityId, cancellationToken);
        return areas.Select(a => a.ToDto()).ToList();
    }

    public async Task<ServiceResult<AreaDto>> CreateAreaAsync(CreateAreaRequest request, CancellationToken cancellationToken = default)
    {
        var city = await _unitOfWork.Master.GetCityByIdAsync(request.CityId, cancellationToken);
        if (city == null)
            return ServiceResult<AreaDto>.BadRequest("Invalid CityId.");

        var area = new Area
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            PostalCode = request.PostalCode,
            CityId = request.CityId
        };

        await _unitOfWork.Master.AddAreaAsync(area, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<AreaDto>.Ok(area.ToDto(city.Name));
    }

    public async Task<List<SchoolDto>> GetSchoolsAsync(Guid? cityId, CancellationToken cancellationToken = default)
    {
        var schools = await _unitOfWork.Master.GetSchoolsWithCityAndStudentsAsync(cityId, cancellationToken);
        return schools.Select(s => s.ToDto()).ToList();
    }

    public async Task<ServiceResult<SchoolDto>> CreateSchoolAsync(CreateSchoolRequest request, CancellationToken cancellationToken = default)
    {
        var city = await _unitOfWork.Master.GetCityByIdAsync(request.CityId, cancellationToken);
        if (city == null)
            return ServiceResult<SchoolDto>.BadRequest("Invalid CityId.");

        TimeOnly.TryParse(request.LunchStartTime, out var startTime);
        TimeOnly.TryParse(request.LunchEndTime, out var endTime);

        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Code = request.Code.ToUpper().Trim(),
            CityId = request.CityId,
            Address = request.Address,
            ContactPerson = request.ContactPerson,
            ContactPhone = request.ContactPhone,
            DropLocation = request.DropLocation,
            LunchStartTime = startTime == default ? new TimeOnly(12, 0) : startTime,
            LunchEndTime = endTime == default ? new TimeOnly(12, 45) : endTime
        };

        await _unitOfWork.Master.AddSchoolAsync(school, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<SchoolDto>.Ok(school.ToDto(city.Name));
    }

    public async Task<List<HubDto>> GetHubsAsync(Guid? cityId, CancellationToken cancellationToken = default)
    {
        var hubs = await _unitOfWork.Master.GetHubsWithCityAsync(cityId, cancellationToken);
        return hubs.Select(h => h.ToDto()).ToList();
    }

    public async Task<ServiceResult<HubDto>> CreateHubAsync(CreateHubRequest request, CancellationToken cancellationToken = default)
    {
        var city = await _unitOfWork.Master.GetCityByIdAsync(request.CityId, cancellationToken);
        if (city == null)
            return ServiceResult<HubDto>.BadRequest("Invalid CityId.");

        var hub = new Hub
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Code = request.Code.ToUpper().Trim(),
            CityId = request.CityId,
            Address = request.Address,
            InchargeName = request.InchargeName,
            InchargePhone = request.InchargePhone
        };

        await _unitOfWork.Master.AddHubAsync(hub, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ServiceResult<HubDto>.Ok(hub.ToDto(city.Name));
    }
}
