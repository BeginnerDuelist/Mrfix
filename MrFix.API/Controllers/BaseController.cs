#region

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MrFix.Shared.Models.Dto.ValidationDto;
using System.Collections.Generic;
using System.Linq;
using System.Net;

#endregion

namespace MrFix.API.Controllers
{
    [Authorize]
    public class BaseController : Controller
    {
        [NonAction]
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult InternalServerError()
        {
            return new StatusCodeResult((int)HttpStatusCode.InternalServerError);
        }

        [NonAction]
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult ErrorResponse(Dictionary<string, string> errors)
        {
            if (errors == null || !errors.Any())
            {
                return InternalServerError();
            }
            
            List<ValidationErrorDto> validationErrors = errors
                .Select(kvp => new ValidationErrorDto(kvp.Key, errorCode: kvp.Value))
                .ToList();
            
            return ForValidationErrors(validationErrors);
        }

        [NonAction]
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult DynamicResultResponse(bool result, Dictionary<string, string>? errors = null)
        {
            return result ? Ok() : ErrorResponse(errors);
        }
        
        [NonAction]
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult DynamicResultResponse<T>(bool result, T data) where T: class
        {
            return DynamicResultResponse(result, data, null);
        }
        
        [NonAction]
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult DynamicResultResponse<T>((bool result, T data) result) where T: class
        {
            return DynamicResultResponse(result.result, result.data, null);
        }
        
        [NonAction]
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult DynamicResultResponse<T>(bool result, T data, Dictionary<string, string>? errors = null)
            where T : class
        {
            return result ? Ok(data) : ErrorResponse(errors);
        }

        [NonAction]
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult DynamicResultResponse((bool succes, Dictionary<string, string> errors) result)
        {
            return DynamicResultResponse(result.succes, result.errors);
        }

        [NonAction]
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult DynamicResultResponse<T>((bool success, T data, Dictionary<string, string> errors) result)
            where T : class
        {
            return DynamicResultResponse(result.success, result.data, result.errors);
        }

        [NonAction]
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult DynamicResultResponse<T>(List<T> data) where T : class
        {
            return data != null ? Ok(data) : NotFound();
        }

        [NonAction]
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult DynamicResultResponse<T>(T? data) where T : class
        {
            return data != null ? Ok(data) : NotFound();
        }

        private IActionResult ForValidationErrors(List<ValidationErrorDto> errors)
        {
            return new ObjectResult( new ProblemDetails()
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Title = "One or more validation errors occurred.",
                Status = StatusCodes.Status400BadRequest,
                Instance = HttpContext.Request.Path,
                Extensions =
                {
                    ["traceId"] = HttpContext.TraceIdentifier,
                    ["errors"] = errors
                }
            })
            {
                StatusCode = StatusCodes.Status400BadRequest
            };
        }
    }
}

