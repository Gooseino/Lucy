using API1.DTOs;
using API1.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API1.Controllers
{
    public abstract class ApiControllerBase : ControllerBase
    {
        protected IActionResult PagedOk<T>(PagedResult<T> result)
        {
            Response.Headers["X-Total-Count"] = result.TotalCount.ToString();
            return Ok(result.Items);
        }

        protected IActionResult Failure(ServiceResult result) => result.Status switch
        {
            ServiceStatus.NotFound => Problem(title: "Not Found", detail: result.Error, statusCode: StatusCodes.Status404NotFound),
            ServiceStatus.Conflict => Problem(title: "Conflict", detail: result.Error, statusCode: StatusCodes.Status409Conflict),
            ServiceStatus.Unauthorized => Problem(title: "Unauthorized", detail: result.Error, statusCode: StatusCodes.Status401Unauthorized),
            ServiceStatus.Forbidden => Problem(title: "Forbidden", detail: result.Error, statusCode: StatusCodes.Status403Forbidden),
            _ => Problem()
        };

        protected IActionResult NoContentOr(ServiceResult result) => result.IsSuccess ? NoContent() : Failure(result);

        protected IActionResult Forbidden(string detail) =>
            Problem(title: "Forbidden", detail: detail, statusCode: StatusCodes.Status403Forbidden);

        protected IActionResult Forbidden(AuthorizationResult result) =>
            Forbidden(result.Failure?.FailureReasons.FirstOrDefault()?.Message ?? "Недостаточно прав");
    }
}
