using Microsoft.AspNetCore.Mvc;
using TiffinService.BusinessEntities.DTOs;

namespace TiffinService.Api.Controllers;

internal static class ControllerExtensions
{
    public static ActionResult<T> ToActionResult<T>(this ControllerBase controller, ServiceResult<T> result)
    {
        if (result.IsSuccess)
            return controller.Ok(result.Data);

        return result.StatusCode switch
        {
            ServiceStatusCode.Unauthorized => controller.Unauthorized(new { message = result.ErrorMessage }),
            ServiceStatusCode.NotFound => controller.NotFound(new { message = result.ErrorMessage }),
            _ => controller.BadRequest(new { message = result.ErrorMessage })
        };
    }

    public static IActionResult ToMessageActionResult(this ControllerBase controller, ServiceResult<string> result)
    {
        if (result.IsSuccess)
            return controller.Ok(new { message = result.Data });

        return result.StatusCode switch
        {
            ServiceStatusCode.Unauthorized => controller.Unauthorized(new { message = result.ErrorMessage }),
            ServiceStatusCode.NotFound => controller.NotFound(new { message = result.ErrorMessage }),
            _ => controller.BadRequest(new { message = result.ErrorMessage })
        };
    }
}
