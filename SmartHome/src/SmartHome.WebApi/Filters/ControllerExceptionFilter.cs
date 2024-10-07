using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SmartHome.BusinessLogic.Utility.Exceptions;

namespace SmartHome.WebApi.Filters;

public class ControllerExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var exceptionType = context.Exception.GetType();

        if (exceptionType == typeof(ArgumentException))
        {
            context.Result = new BadRequestObjectResult(new
            {
                Message = "Uno de los parámetros es nulo o incorrecto.",
                Details = context.Exception.Message
            });
            context.HttpContext.Response.StatusCode = 400;
        }
        else if (exceptionType == typeof(PermissionDeniedException))
        {
            context.Result = new ObjectResult(new
            {
                Message = "No estás autorizado para realizar esta acción."
            })
            {
                StatusCode = 401
            };
        }
        else if (exceptionType == typeof(InvalidOperationException))
        {
            context.Result = new ObjectResult(new
            {
                Message = "La operación solicitada no es válida.",
                Details = context.Exception.Message
            })
            {
                StatusCode = 409
            };
        }
        else if (exceptionType == typeof(DataAccessException))
        {
            context.Result = new ObjectResult(new
            {
                Message = "Error con la base de datos.",
                Details = context.Exception.Message
            })
            {
                StatusCode = 500
            };
        }
        else
        {
            context.Result = new ObjectResult(new
            {
                Message = "Ocurrió un error inesperado.",
                Details = context.Exception.Message
            })
            {
                StatusCode = 500
            };
        }

        context.ExceptionHandled = true;
    }
}
