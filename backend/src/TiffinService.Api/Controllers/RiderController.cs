using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiffinService.Application.DTOs;
using TiffinService.Application.Interfaces;
using TiffinService.Domain;
using TiffinService.Domain.Entities;

namespace TiffinService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RiderController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly IManifestService _manifestService;

    public RiderController(IApplicationDbContext context, IManifestService manifestService)
    {
        _context = context;
        _manifestService = manifestService;
    }

    [HttpGet("list")]
    public async Task<ActionResult<List<RiderDto>>> GetRiders()
    {
        var riders = await _context.RiderProfiles
            .Include(r => r.User)
            .Include(r => r.AssignedAreas)
                .ThenInclude(ra => ra.Area)
                    .ThenInclude(a => a.City)
            .ToListAsync();

        var dtos = riders.Select(r => new RiderDto(
            Id: r.Id,
            UserId: r.UserId,
            FullName: r.User.FullName,
            PhoneNumber: r.User.PhoneNumber,
            Email: r.User.Email,
            RiderType: r.RiderType.ToString(),
            VehicleNumber: r.VehicleNumber,
            DrivingLicenseNumber: r.DrivingLicenseNumber,
            PreferredCityId: r.PreferredCityId,
            PreferredCityName: null,
            IsAvailable: r.IsAvailable,
            AssignedAreas: r.AssignedAreas.Select(ra => new AreaDto(
                ra.Area.Id,
                ra.Area.Name,
                ra.Area.PostalCode,
                ra.Area.CityId,
                ra.Area.City.Name,
                0
            )).ToList()
        )).ToList();

        return Ok(dtos);
    }

    [HttpPost("assign-areas")]
    public async Task<IActionResult> AssignAreas([FromBody] AssignRiderAreaRequest request)
    {
        var existing = await _context.RiderAreas
            .Where(ra => ra.RiderId == request.RiderId)
            .ToListAsync();

        _context.RiderAreas.RemoveRange(existing);

        foreach (var areaId in request.AreaIds)
        {
            _context.RiderAreas.Add(new RiderArea
            {
                Id = Guid.NewGuid(),
                RiderId = request.RiderId,
                AreaId = areaId
            });
        }

        await _context.SaveChangesAsync();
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
    {
        var delivery = await _context.DailyDeliveries.FindAsync(request.DeliveryId);
        if (delivery == null) return NotFound();

        delivery.Status = DailyTiffinStatus.PickupFailed;
        delivery.NotesOrFailureReason = request.Reason;
        delivery.CollectionRiderId = request.RiderId;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Pickup exception recorded." });
    }

    [HttpPost("hub-inward")]
    public async Task<IActionResult> HubInward([FromBody] HubInwardRequest request)
    {
        var success = await _manifestService.RecordHubInwardAsync(request.HubId, request.RiderId, request.DeliveryIds);
        return Ok(new { message = "Batch submitted to Collection Hub successfully." });
    }

    [HttpGet("school-dispatches")]
    public async Task<ActionResult<List<SchoolDeliveryDispatchDto>>> GetSchoolDispatches()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var readyDeliveries = await _context.DailyDeliveries
            .Include(d => d.Student)
                .ThenInclude(s => s.School)
            .Where(d => d.DeliveryDate == today && 
                       (d.Status == DailyTiffinStatus.SortedForSchool || d.Status == DailyTiffinStatus.OutForSchoolDelivery))
            .ToListAsync();

        var grouped = readyDeliveries
            .GroupBy(d => d.Student.School)
            .Select(g => new SchoolDeliveryDispatchDto(
                SchoolId: g.Key.Id,
                SchoolName: g.Key.Name,
                SchoolCode: g.Key.Code,
                DropLocation: g.Key.DropLocation,
                ReadyTiffinsCount: g.Count(),
                Tiffins: g.Select(d => new SchoolTiffinItemDto(
                    d.Id,
                    d.Student.FullName,
                    d.Student.GradeSection,
                    d.Status.ToString()
                )).ToList()
            ))
            .ToList();

        return Ok(grouped);
    }

    [HttpPost("confirm-school-delivery")]
    public async Task<IActionResult> ConfirmSchoolDelivery([FromBody] ConfirmSchoolDeliveryRequest request)
    {
        var success = await _manifestService.ConfirmSchoolDeliveryAsync(
            request.SchoolId, request.RiderId, request.ReceivedByPersonName, request.Notes);

        return Ok(new { message = "School delivery completed and parents notified!" });
    }
}
