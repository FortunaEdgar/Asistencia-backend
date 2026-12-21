using Microsoft.AspNetCore.Mvc;

namespace Backend.Common;

// Convierte un Result en la respuesta HTTP correcta
public static class ResultExtensions
{
    public static IActionResult ToActionResult<T>(
        this ControllerBase controller, Result<T> result, Func<T, IActionResult> onSuccess)
    {
        return result.Error switch
        {
            ResultError.NotFound => controller.NotFound(new { message = result.Message }),
            ResultError.Conflict => controller.Conflict(new { message = result.Message }),
            ResultError.Invalid => controller.BadRequest(new { message = result.Message }),
            _ => onSuccess(result.Value!),
        };
    }
}
