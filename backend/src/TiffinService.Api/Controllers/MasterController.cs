using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiffinService.Application.DTOs;
using TiffinService.Application.Interfaces;
using TiffinService.Domain.Entities;

namespace TiffinService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MasterController : ControllerBase
{
    private readonly IApplicationDbContext _context;

    public MasterController(IApplicationDbContext context)
    {
        _context = context;
    }

    // --- Cities ---
    [HttpGet("cities")]
    public async Task<ActionResult<List<CityDto>>> GetCities()
    {
        var cities = await _context.Cities
            .Include(c => c.Areas)
            .Include(c => c.Schools)
            .Select(c => new CityDto(
                c.Id,
                c.Name,
                c.State,
                c.Areas.Count,
                c.Schools.Count
            ))
            .ToListAsync();

        return Ok(cities);
    }

    [HttpPost("cities")]
    public async Task<ActionResult<CityDto>> CreateCity([FromBody] CreateCityRequest request)
    {
        var city = new City
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            State = request.State
        };

        _context.Cities.Add(city);
        await _context.SaveChangesAsync();

        return Ok(new CityDto(city.Id, city.Name, city.State, 0, 0));
    }

    // --- Areas ---
    [HttpGet("areas")]
    public async Task<ActionResult<List<AreaDto>>> GetAreas([FromQuery] Guid? cityId)
    {
        var query = _context.Areas
            .Include(a => a.City)
            .Include(a => a.Students)
            .AsQueryable();

        if (cityId.HasValue)
        {
            query = query.Where(a => a.CityId == cityId.Value);
        }

        var list = await query
            .Select(a => new AreaDto(
                a.Id,
                a.Name,
                a.PostalCode,
                a.CityId,
                a.City.Name,
                a.Students.Count
            ))
            .ToListAsync();

        return Ok(list);
    }

    [HttpPost("areas")]
    public async Task<ActionResult<AreaDto>> CreateArea([FromBody] CreateAreaRequest request)
    {
        var city = await _context.Cities.FindAsync(request.CityId);
        if (city == null) return BadRequest(new { message = "Invalid CityId." });

        var area = new Area
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            PostalCode = request.PostalCode,
            CityId = request.CityId
        };

        _context.Areas.Add(area);
        await _context.SaveChangesAsync();

        return Ok(new AreaDto(area.Id, area.Name, area.PostalCode, city.Id, city.Name, 0));
    }

    // --- Schools ---
    [HttpGet("schools")]
    public async Task<ActionResult<List<SchoolDto>>> GetSchools([FromQuery] Guid? cityId)
    {
        var query = _context.Schools
            .Include(s => s.City)
            .Include(s => s.Students)
            .AsQueryable();

        if (cityId.HasValue)
        {
            query = query.Where(s => s.CityId == cityId.Value);
        }

        var list = await query
            .Select(s => new SchoolDto(
                s.Id,
                s.Name,
                s.Code,
                s.CityId,
                s.City.Name,
                s.Address,
                s.ContactPerson,
                s.ContactPhone,
                s.DropLocation,
                s.LunchStartTime.ToString("HH:mm"),
                s.LunchEndTime.ToString("HH:mm"),
                s.Students.Count
            ))
            .ToListAsync();

        return Ok(list);
    }

    [HttpPost("schools")]
    public async Task<ActionResult<SchoolDto>> CreateSchool([FromBody] CreateSchoolRequest request)
    {
        var city = await _context.Cities.FindAsync(request.CityId);
        if (city == null) return BadRequest(new { message = "Invalid CityId." });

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

        _context.Schools.Add(school);
        await _context.SaveChangesAsync();

        return Ok(new SchoolDto(
            school.Id,
            school.Name,
            school.Code,
            city.Id,
            city.Name,
            school.Address,
            school.ContactPerson,
            school.ContactPhone,
            school.DropLocation,
            school.LunchStartTime.ToString("HH:mm"),
            school.LunchEndTime.ToString("HH:mm"),
            0
        ));
    }

    // --- Hubs ---
    [HttpGet("hubs")]
    public async Task<ActionResult<List<HubDto>>> GetHubs([FromQuery] Guid? cityId)
    {
        var query = _context.Hubs
            .Include(h => h.City)
            .AsQueryable();

        if (cityId.HasValue)
        {
            query = query.Where(h => h.CityId == cityId.Value);
        }

        var list = await query
            .Select(h => new HubDto(
                h.Id,
                h.Name,
                h.Code,
                h.CityId,
                h.City.Name,
                h.Address,
                h.InchargeName,
                h.InchargePhone
            ))
            .ToListAsync();

        return Ok(list);
    }

    [HttpPost("hubs")]
    public async Task<ActionResult<HubDto>> CreateHub([FromBody] CreateHubRequest request)
    {
        var city = await _context.Cities.FindAsync(request.CityId);
        if (city == null) return BadRequest(new { message = "Invalid CityId." });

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

        _context.Hubs.Add(hub);
        await _context.SaveChangesAsync();

        return Ok(new HubDto(
            hub.Id,
            hub.Name,
            hub.Code,
            city.Id,
            city.Name,
            hub.Address,
            hub.InchargeName,
            hub.InchargePhone
        ));
    }
}
