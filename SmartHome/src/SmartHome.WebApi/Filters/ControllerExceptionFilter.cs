using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Utility.Exceptions;

namespace SmartHome.WebApi.Filters;

public class ControllerExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var exceptionType = context.Exception.GetType();

        if (exceptionType == typeof(ArgumentException))
        {
            context.Result = new BadRequestObjectResult(new ErrorResponse
            {
                Message = "One of the parameters is null or incorrect.",
                Details = context.Exception.Message
            });
            context.HttpContext.Response.StatusCode = 400;
        }
        else if (exceptionType == typeof(PermissionDeniedException))
        {
            context.Result = new ObjectResult(new ErrorResponse
            {
                Message = "You are not authorized to perform this action.",
                Details = context.Exception.Message
            })
            {
                StatusCode = 401
            };
        }
        else if (exceptionType == typeof(InvalidOperationException))
        {
            context.Result = new ObjectResult(new ErrorResponse
            {
                Message = "The requested operation is not valid.",
                Details = context.Exception.Message
            })
            {
                StatusCode = 409
            };
        }
        else if (exceptionType == typeof(SqlException) || exceptionType == typeof(DbUpdateException))
        {
            context.Result = new ObjectResult(new ErrorResponse
            {
                Message = "Error with database.",
                Details = context.Exception.Message
            })
            {
                StatusCode = 500
            };
        }
        else
        {
            context.Result = new ObjectResult(new ErrorResponse
            {
                Message = "An unexpected error occurred.",
                Details = context.Exception.Message
            })
            {
                StatusCode = 500
            };
        }

        context.ExceptionHandled = true;
    }
}

public class ErrorResponse
{
    public string? Message { get; set; }
    public string? Details { get; set; }
}
