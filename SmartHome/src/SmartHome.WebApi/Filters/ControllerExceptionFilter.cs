using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SmartHome.BusinessLogic.Utility.Exceptions;

namespace SmartHome.WebApi.Filters;

public class ControllerExceptionFilter : IExceptionFilter
{
    #region ObjectResults
    private readonly Dictionary<Type, IActionResult> _errors = new();
    #endregion

    public void OnException(ExceptionContext context)
    {
        var exception = context.Exception;
        var response = _errors.GetValueOrDefault(exception.GetType());

        response.GetType().GetProperty("Details")?.SetValue(response, exception.Message);
        context.Result = response;
    }
}
