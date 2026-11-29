using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiffinService.BusinessEntities.DTOs;
using TiffinService.BusinessLogicLayer.Interfaces;

namespace TiffinService.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class RiderController : ControllerBase
{
    private readonly IRiderService _riderService;
    private readonly IManifestService _manifestService;

    public RiderController(IRiderService riderService, IManifestService manifestService)
    {
        _riderService = riderService;
        _manifestService = manifestService;
    }

    [HttpGet("list")]
    public async Task<ActionResult<List<RiderDto>>> GetRiders()
        => Ok(await _riderService.GetRidersAsync());

    [Authorize(Roles = "Admin,HubOperator")]
    [HttpPost("assign-areas")]
    public async Task<IActionResult> AssignAreas([FromBody] AssignRiderAreaRequest request)
    {
        await _riderService.AssignAreasAsync(request);
        return Ok(new { message = "Rider areas updated successfully." });
    }

    [HttpGet("manifest/{riderId}")]
    public async Task<ActionResult<List<RiderPickupItemDto>>> GetManifest(Guid riderId, [FromQuery] string? date)
    {
        var parsedDate = string.IsNullOrEmpty(date)
            ? DateOnly.FromDateTime(DateTime.UtcNow)
            : DateOnly.Parse(date);

        var list = await _manifestService.GetRiderPickupManifestAsync(riderId, parsedDate);
        return Ok(list);
    }

    [HttpPost("scan-pickup")]
    public async Task<IActionResult> ScanPickup([FromBody] ScanPickupRequest request)
    {
        var success = await _manifestService.RecordPickupScanAsync(
            request.QrCodeToken, request.RiderId, request.Latitude, request.Longitude);

        if (!success)
        {
            return BadRequest(new { message = "Could not record pickup. Please check QR code or student active status." });
        }

        return Ok(new { message = "Pickup verified and recorded successfully!" });
    }

    [HttpPost("report-pickup-failed")]
    public async Task<IActionResult> ReportPickupFailed([FromBody] ReportPickupFailedRequest request)
        => this.ToMessageActionResult(await _riderService.ReportPickupFailedAsync(request));

    [HttpPost("hub-inward")]
    public async Task<IActionResult> HubInward([FromBody] HubInwardRequest request)
    {
        await _manifestService.RecordHubInwardAsync(request.HubId, request.RiderId, request.DeliveryIds);
        return Ok(new { message = "Batch submitted to Collection Hub successfully." });
    }

    [HttpGet("school-dispatches")]
    public async Task<ActionResult<List<SchoolDeliveryDispatchDto>>> GetSchoolDispatches()
        => Ok(await _riderService.GetSchoolDispatchesAsync());

    [HttpPost("confirm-school-delivery")]
    public async Task<IActionResult> ConfirmSchoolDelivery([FromBody] ConfirmSchoolDeliveryRequest request)
    {
        await _manifestService.ConfirmSchoolDeliveryAsync(
            request.SchoolId, request.RiderId, request.ReceivedByPersonName, request.Notes);

        return Ok(new { message = "School delivery completed and parents notified!" });
    }
}
