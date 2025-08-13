using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WebApp.DTO;
using WebApp.Constants.Validation;

namespace WebApp.Filters;

public class WrapResponseAttribute : ResultFilterAttribute
{
    public override void OnResultExecuting(ResultExecutingContext context)
    {
        var result = context.Result;

        if (result is BadRequestObjectResult badRequest)
        {
            if (badRequest.Value is ValidationProblemDetails validationProblem)
            {
                var errors = validationProblem.Errors
                    .SelectMany(kvp => kvp.Value)
                    .ToList();

                context.Result = new ObjectResult(ApiResponse<object>.Fail(ValidationMessages.Failed("Validation"), errors))
                {
                    StatusCode = 400
                };
            }
            else
            {
                var message = badRequest.Value?.ToString() ?? ValidationMessages.Failed("Bad request");
                context.Result = new ObjectResult(ApiResponse<object>.Fail(message))
                {
                    StatusCode = 400
                };
            }
        }
        else if (result is NotFoundObjectResult notFound)
        {
            var message = notFound.Value?.ToString() ?? ValidationMessages.UnknownEntity("resource");
            context.Result = new ObjectResult(ApiResponse<object>.Fail(message))
            {
                StatusCode = 404
            };
        }
        else if (result is UnauthorizedResult)
        {
            context.Result = new ObjectResult(ApiResponse<object>.Fail("Unauthorized"))
            {
                StatusCode = 401
            };
        }
        else if (result is ForbidResult)
        {
            context.Result = new ObjectResult(ApiResponse<object>.Fail("Forbidden"))
            {
                StatusCode = 403
            };
        }
        else if (result is StatusCodeResult statusCodeResult)
        {
            if (statusCodeResult.StatusCode == 204)
            {
                context.Result = new StatusCodeResult(204);
            }
            else
            {
                var message = ValidationMessages.Failed($"Error {statusCodeResult.StatusCode}");
                context.Result = new ObjectResult(ApiResponse<object>.Fail(message))
                {
                    StatusCode = statusCodeResult.StatusCode
                };
            }
        }
        else if (result is ObjectResult objectResult)
        {
            if (objectResult.Value is ApiResponse<object>)
            {
                return;
            }

            if (objectResult.Value is ValidationProblemDetails validationProblem)
            {
                var errors = validationProblem.Errors
                    .SelectMany(kvp => kvp.Value)
                    .ToList();

                context.Result = new ObjectResult(ApiResponse<object>.Fail(ValidationMessages.Failed("Validation"), errors))
                {
                    StatusCode = objectResult.StatusCode ?? 400
                };
            }
            else if (objectResult.Value is ProblemDetails problem)
            {
                var message = problem.Title ?? problem.Detail ?? ValidationMessages.Failed("An error occurred");
                context.Result = new ObjectResult(ApiResponse<object>.Fail(message))
                {
                    StatusCode = objectResult.StatusCode ?? 500
                };
            }
            else if (objectResult.StatusCode.HasValue && objectResult.StatusCode >= 400)
            {
                var message = objectResult.Value?.ToString() ?? ValidationMessages.Failed("An error occurred");
                context.Result = new ObjectResult(ApiResponse<object>.Fail(message))
                {
                    StatusCode = objectResult.StatusCode
                };
            }
            else
            {
                context.Result = new ObjectResult(ApiResponse<object>.Ok(objectResult.Value))
                {
                    StatusCode = objectResult.StatusCode ?? 200
                };
            }
        }
        else if (result is EmptyResult)
        {
            context.Result = new StatusCodeResult(204);
        }
        else
        {
            context.Result = new ObjectResult(ApiResponse<object>.Ok(null))
            {
                StatusCode = 200
            };
        }

        base.OnResultExecuting(context);
    }
}