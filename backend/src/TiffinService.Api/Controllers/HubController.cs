using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiffinService.Application.DTOs;
using TiffinService.Application.Interfaces;
using TiffinService.Domain;

namespace TiffinService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HubController : ControllerBase
{
    private readonly IManifestService _manifestService;
    private readonly IApplicationDbContext _context;

    public HubController(IManifestService manifestService, IApplicationDbContext context)
    {
        _manifestService = manifestService;
        _context = context;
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
    public async Task<IActionResult> GetHubSummary([FromQuery] Guid hubId)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var stats = await _context.DailyDeliveries
            .Include(d => d.Student)
                .ThenInclude(s => s.School)
            .Where(d => d.DeliveryDate == today)
            .GroupBy(d => new { d.Student.School.Id, d.Student.School.Name, d.Student.School.Code })
            .Select(g => new
            {
                SchoolId = g.Key.Id,
                SchoolName = g.Key.Name,
                SchoolCode = g.Key.Code,
                TotalExpected = g.Count(d => d.Status != DailyTiffinStatus.AbsentByParent),
                AtHub = g.Count(d => d.Status == DailyTiffinStatus.AtCollectionHub),
                Sorted = g.Count(d => d.Status == DailyTiffinStatus.SortedForSchool),
                Delivered = g.Count(d => d.Status == DailyTiffinStatus.DeliveredToSchool)
            })
            .ToListAsync();

        return Ok(stats);
    }
}
