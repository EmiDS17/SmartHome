using System.Net;
using System.Security.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Utility.Exceptions;

namespace SmartHome.WebApi.Filters;

public class ControllerExceptionFilter : Attribute, IExceptionFilter
{
    #region ObjectResults

    private readonly Dictionary<Type, IActionResult> _errors = new()
    {
        {
            typeof(ArgumentException),
            new BadRequestObjectResult(new ErrorResponse
            {
                Message = "One of the arguments provided is invalid.", Details = string.Empty
            }) { StatusCode = (int)HttpStatusCode.BadRequest }
        },
        {
            typeof(ArgumentNullException),
            new BadRequestObjectResult(new ErrorResponse
            {
                Message = "One of the arguments provided is null.",
                Details = string.Empty
            })
            {
                StatusCode = (int)HttpStatusCode.BadRequest
            }
        },
        {
            typeof(InvalidOperationException),
            new BadRequestObjectResult(new ErrorResponse
            {
                Message = "The requested operation is not valid.",
                Details = string.Empty
            })
            {
                StatusCode = (int)HttpStatusCode.BadRequest
            }
        },
        {
            typeof(AuthenticationException),
            new UnauthorizedObjectResult(new ErrorResponse
            {
                Message = "Authentication failed.",
                Details = string.Empty
            })
            {
                StatusCode = (int)HttpStatusCode.Unauthorized
            }
        },
        {
            typeof(PermissionDeniedException),
            new ObjectResult(new ErrorResponse
            {
                Message = "Permission denied.",
                Details = string.Empty
            })
            {
                StatusCode = (int)HttpStatusCode.Forbidden
            }
        },
        {
            typeof(SqlException),
            new ObjectResult(new ErrorResponse
            {
                Message = "An error occurred while processing your request.",
                Details = string.Empty
            })
            {
                StatusCode = (int)HttpStatusCode.InternalServerError
            }
        },
        {
            typeof(DbUpdateException),
            new ObjectResult(new ErrorResponse
            {
                Message = "An error occurred while processing your request.",
                Details = string.Empty
            })
            {
                StatusCode = (int)HttpStatusCode.InternalServerError
            }
        }
    };

    #endregion

    public void OnException(ExceptionContext context)
    {
        var exception = context.Exception;
        var response = _errors.GetValueOrDefault(exception.GetType());

        if (response == null)
        {
            context.Result = new ObjectResult(new ErrorResponse
            {
                Message = "An error occurred while processing your request.",
                Details = exception.Message
            })
            {
                StatusCode = (int)HttpStatusCode.InternalServerError
            };
            return;
        }

        var errorResponse = response as ObjectResult;
        errorResponse?.Value?.GetType().GetProperty("Details")?.SetValue(errorResponse.Value, exception.Message);

        context.Result = response;
    }
}
