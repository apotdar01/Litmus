using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiffinService.BusinessEntities.DTOs;
using TiffinService.BusinessLogicLayer.Interfaces;

namespace TiffinService.Api.Controllers;

[Authorize(Roles = "Admin,HubOperator")]
[ApiController]
[Route("api/[controller]")]
public class HubController : ControllerBase
{
    private readonly IManifestService _manifestService;
    private readonly IHubService _hubService;

    public HubController(IManifestService manifestService, IHubService hubService)
    {
        _manifestService = manifestService;
        _hubService = hubService;
    }

    [HttpPost("segregate-scan")]
    public async Task<ActionResult<HubSegregateResultDto>> SegregateScan([FromBody] HubSegregateScanRequest request)
    {
        var result = await _manifestService.ProcessHubSegregationScanAsync(request.HubId, request.QrCodeToken);
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpGet("summary")]
    public async Task<ActionResult<List<HubSchoolSummaryDto>>> GetHubSummary([FromQuery] Guid hubId)
        => Ok(await _hubService.GetHubSummaryAsync(hubId));
}
