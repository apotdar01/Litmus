using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiffinService.BusinessEntities.DTOs;
using TiffinService.BusinessLogicLayer.Interfaces;

namespace TiffinService.Api.Controllers;

[Authorize(Roles = "Admin,HubOperator")]
[ApiController]
[Route("api/[controller]")]
public class OperationsController : ControllerBase
{
    private readonly IManifestService _manifestService;

    public OperationsController(IManifestService manifestService)
    {
        _manifestService = manifestService;
    }

    [HttpPost("generate-manifest")]
    public async Task<IActionResult> GenerateDailyManifest([FromQuery] string? date)
    {
        var targetDate = string.IsNullOrEmpty(date)
            ? DateOnly.FromDateTime(DateTime.UtcNow)
            : DateOnly.Parse(date);

        var count = await _manifestService.GenerateDailyManifestAsync(targetDate);
        return Ok(new { message = $"Daily manifest generated for {targetDate:yyyy-MM-dd}", createdCount = count });
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<OperationsDashboardStatsDto>> GetDashboard([FromQuery] string? date)
    {
        var targetDate = string.IsNullOrEmpty(date)
            ? DateOnly.FromDateTime(DateTime.UtcNow)
            : DateOnly.Parse(date);

        var stats = await _manifestService.GetDashboardStatsAsync(targetDate);
        return Ok(stats);
    }
}
