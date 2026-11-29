using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiffinService.BusinessEntities.DTOs;
using TiffinService.BusinessLogicLayer.Interfaces;

namespace TiffinService.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ParentController : ControllerBase
{
    private readonly IParentService _parentService;

    public ParentController(IParentService parentService)
    {
        _parentService = parentService;
    }

    [HttpGet("students/{parentId}")]
    public async Task<ActionResult<List<StudentDto>>> GetStudents(Guid parentId)
        => Ok(await _parentService.GetStudentsAsync(parentId));

    [HttpPost("students")]
    public async Task<ActionResult<StudentDto>> RegisterStudent([FromQuery] Guid parentId, [FromBody] RegisterStudentRequest request)
        => this.ToActionResult(await _parentService.RegisterStudentAsync(parentId, request));

    [HttpPost("absence")]
    public async Task<IActionResult> MarkAbsence([FromBody] MarkAbsenceRequest request)
        => this.ToMessageActionResult(await _parentService.MarkAbsenceAsync(request));

    [HttpPost("renew-subscription")]
    public async Task<IActionResult> RenewSubscription([FromBody] RenewSubscriptionRequest request)
        => this.ToMessageActionResult(await _parentService.RenewSubscriptionAsync(request));

    [HttpGet("qr-badge/{studentId}")]
    public async Task<IActionResult> GetQrBadge(Guid studentId)
    {
        var result = await _parentService.GetQrBadgePngAsync(studentId);
        if (!result.IsSuccess)
            return NotFound();

        return File(result.Data!, "image/png");
    }
}
