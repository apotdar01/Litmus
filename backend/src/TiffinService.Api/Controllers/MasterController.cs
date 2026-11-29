using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiffinService.BusinessEntities.DTOs;
using TiffinService.BusinessLogicLayer.Interfaces;

namespace TiffinService.Api.Controllers;

[Authorize(Roles = "Admin,HubOperator")]
[ApiController]
[Route("api/[controller]")]
public class MasterController : ControllerBase
{
    private readonly IMasterService _masterService;

    public MasterController(IMasterService masterService)
    {
        _masterService = masterService;
    }

    [HttpGet("cities")]
    public async Task<ActionResult<List<CityDto>>> GetCities()
        => Ok(await _masterService.GetCitiesAsync());

    [Authorize(Roles = "Admin")]
    [HttpPost("cities")]
    public async Task<ActionResult<CityDto>> CreateCity([FromBody] CreateCityRequest request)
        => Ok(await _masterService.CreateCityAsync(request));

    [HttpGet("areas")]
    public async Task<ActionResult<List<AreaDto>>> GetAreas([FromQuery] Guid? cityId)
        => Ok(await _masterService.GetAreasAsync(cityId));

    [Authorize(Roles = "Admin")]
    [HttpPost("areas")]
    public async Task<ActionResult<AreaDto>> CreateArea([FromBody] CreateAreaRequest request)
        => this.ToActionResult(await _masterService.CreateAreaAsync(request));

    [HttpGet("schools")]
    public async Task<ActionResult<List<SchoolDto>>> GetSchools([FromQuery] Guid? cityId)
        => Ok(await _masterService.GetSchoolsAsync(cityId));

    [Authorize(Roles = "Admin")]
    [HttpPost("schools")]
    public async Task<ActionResult<SchoolDto>> CreateSchool([FromBody] CreateSchoolRequest request)
        => this.ToActionResult(await _masterService.CreateSchoolAsync(request));

    [HttpGet("hubs")]
    public async Task<ActionResult<List<HubDto>>> GetHubs([FromQuery] Guid? cityId)
        => Ok(await _masterService.GetHubsAsync(cityId));

    [Authorize(Roles = "Admin")]
    [HttpPost("hubs")]
    public async Task<ActionResult<HubDto>> CreateHub([FromBody] CreateHubRequest request)
        => this.ToActionResult(await _masterService.CreateHubAsync(request));
}
