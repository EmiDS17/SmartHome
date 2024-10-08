using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Moq;
using SmartHome.BusinessLogic.Utility.Exceptions;
using SmartHome.WebApi.Filters;

namespace SmartHome.WebApi.Tests.FilterTests;

[TestClass]
public class ControllerExceptionFilterTests
{
    private ControllerExceptionFilter? _filter;

    [TestInitialize]
    public void Setup()
    {
        _filter = new ControllerExceptionFilter();
    }

    [TestMethod]
    public void OnException_ShouldReturn400_ForArgumentException()
    {
        // Arrange
        var exception = new ArgumentException("Invalid parameter.");
        var context = CreateExceptionContext(exception);

        // Act
        _filter.OnException(context);

        // Assert
        Assert.IsTrue(context.ExceptionHandled);
        Assert.IsInstanceOfType(context.Result, typeof(BadRequestObjectResult));

        var result = context.Result as BadRequestObjectResult;
        Assert.AreEqual(400, context.HttpContext.Response.StatusCode);
        var errorResponse = result.Value as ErrorResponse;
        Assert.IsNotNull(errorResponse);
        Assert.AreEqual("One of the parameters is null or incorrect.", errorResponse.Message);
        Assert.AreEqual("Invalid parameter.", errorResponse.Details);
    }

    [TestMethod]
    public void OnException_ShouldReturn401_ForPermissionDeniedException()
    {
        // Arrange
        var exception = new PermissionDeniedException("Access denied.");
        var context = CreateExceptionContext(exception);

        // Act
        _filter.OnException(context);

        // Assert
        Assert.IsTrue(context.ExceptionHandled);
        Assert.IsInstanceOfType(context.Result, typeof(ObjectResult));

        var result = context.Result as ObjectResult;
        Assert.AreEqual(401, result.StatusCode);
        Assert.AreEqual("You are not authorized to perform this action.", (result.Value as dynamic).Message);
    }

    [TestMethod]
    public void OnException_ShouldReturn409_ForInvalidOperationException()
    {
        // Arrange
        var exception = new InvalidOperationException("Invalid operation.");
        var context = CreateExceptionContext(exception);

        // Act
        _filter.OnException(context);

        // Assert
        Assert.IsTrue(context.ExceptionHandled);
        Assert.IsInstanceOfType(context.Result, typeof(ObjectResult));

        var result = context.Result as ObjectResult;
        Assert.AreEqual(409, result.StatusCode);
        Assert.AreEqual("The requested operation is not valid.", (result.Value as dynamic).Message);
    }

    [TestMethod]
    public void OnException_ShouldReturn500_ForDataAccessException()
    {
        // Arrange
        var exception = new DataAccessException("Database error.");
        var context = CreateExceptionContext(exception);

        // Act
        _filter.OnException(context);

        // Assert
        Assert.IsTrue(context.ExceptionHandled);
        Assert.IsInstanceOfType(context.Result, typeof(ObjectResult));

        var result = context.Result as ObjectResult;
        Assert.AreEqual(500, result.StatusCode);
        Assert.AreEqual("Error with database.", (result.Value as dynamic).Message);
    }

    [TestMethod]
    public void OnException_ShouldReturn500_ForUnexpectedException()
    {
        // Arrange
        var exception = new Exception("Unexpected error.");
        var context = CreateExceptionContext(exception);

        // Act
        _filter.OnException(context);

        // Assert
        Assert.IsTrue(context.ExceptionHandled);
        Assert.IsInstanceOfType(context.Result, typeof(ObjectResult));

        var result = context.Result as ObjectResult;
        Assert.AreEqual(500, result.StatusCode);
        Assert.AreEqual("An unexpected error occurred.", (result.Value as dynamic).Message);
    }

    // Método auxiliar para crear el contexto de la excepción
    private ExceptionContext CreateExceptionContext(Exception exception)
    {
        var httpContextMock = new Mock<HttpContext>();
        var responseMock = new Mock<HttpResponse>();
        httpContextMock.SetupGet(c => c.Response).Returns(responseMock.Object);
        responseMock.SetupProperty(r => r.StatusCode);

        var actionContext = new ActionContext(
            httpContextMock.Object,
            new Microsoft.AspNetCore.Routing.RouteData(),
            new Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor());

        var context = new ExceptionContext(actionContext, new List<IFilterMetadata>())
        {
            Exception = exception
        };

        return context;
    }
}
