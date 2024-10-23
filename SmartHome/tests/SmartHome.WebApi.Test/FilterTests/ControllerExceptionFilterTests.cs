using System.Net;
using System.Security.Authentication;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Moq;
using SmartHome.BusinessLogic.Utility.Exceptions;
using SmartHome.WebApi.Filters;

namespace SmartHome.WebApi.Test.FilterTests;

[TestClass]
public class ControllerExceptionFilterTests
{
    private ExceptionContext _context = null!;
    private ControllerExceptionFilter _filter = null!;

    [TestInitialize]
    public void Setup()
    {
        _context = new ExceptionContext(
            new ActionContext(
                new Mock<HttpContext>().Object,
                new RouteData(),
                new ActionDescriptor()),
            new List<IFilterMetadata>());

        _filter = new ControllerExceptionFilter();
    }

    [TestMethod]
    public void OnException_WhenExceptionIsNotRegistered_ShouldReturnInternalServerError()
    {
        // Arrange
        var exception = new Exception("Not registered");
        _context.Exception = exception;

        // Act
        _filter.OnException(_context);

        // Assert
        var response = _context.Result;

        response.Should().NotBeNull();
        var concreteResponse = response as ObjectResult;
        concreteResponse.Should().NotBeNull();
        concreteResponse.StatusCode.Should().Be((int)HttpStatusCode.InternalServerError);
        GetMessage(concreteResponse.Value!).Should().Be("An error occurred while processing your request.");
        GetDetails(concreteResponse.Value!).Should().Be(exception.Message);
    }

    [TestMethod]
    public void OnException_WhenExceptionIsArgumentException_ShouldReturnBadRequest()
    {
        // Arrange
        var exception = new ArgumentException("Argument exception");
        _context.Exception = exception;

        // Act
        _filter.OnException(_context);

        // Assert
        var response = _context.Result;

        response.Should().NotBeNull();
        var concreteResponse = response as ObjectResult;
        concreteResponse.Should().NotBeNull();
        concreteResponse.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);
        GetMessage(concreteResponse.Value!).Should().Be("One of the arguments provided is invalid.");
        GetDetails(concreteResponse.Value!).Should().Be(exception.Message);
    }

    [TestMethod]
    public void OnException_WhenExceptionIsInvalidOperationException_ShouldReturnBadRequest()
    {
        // Arrange
        var exception = new InvalidOperationException("Invalid operation");
        _context.Exception = exception;

        // Act
        _filter.OnException(_context);

        // Assert
        var response = _context.Result;

        response.Should().NotBeNull();
        var concreteResponse = response as ObjectResult;
        concreteResponse.Should().NotBeNull();
        concreteResponse.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);
        GetMessage(concreteResponse.Value!).Should().Be("The requested operation is not valid.");
        GetDetails(concreteResponse.Value!).Should().Be(exception.Message);
    }

    [TestMethod]
    public void OnException_WhenExceptionIsAuthenticationException_ShouldReturnUnauthorized()
    {
        // Arrange
        var exception = new AuthenticationException("Invalid credentials or token");
        _context.Exception = exception;

        // Act
        _filter.OnException(_context);

        // Assert
        var response = _context.Result;

        response.Should().NotBeNull();
        var concreteResponse = response as ObjectResult;
        concreteResponse.Should().NotBeNull();
        concreteResponse.StatusCode.Should().Be((int)HttpStatusCode.Unauthorized);
        GetMessage(concreteResponse.Value!).Should().Be("Authentication failed.");
        GetDetails(concreteResponse.Value!).Should().Be(exception.Message);
    }

    [TestMethod]
    public void OnException_WhenExceptionIsPermissionDeniedException_ShouldReturnForbidden()
    {
        // Arrange
        var exception = new PermissionDeniedException("You don't have permission to perform this action.");
        _context.Exception = exception;

        // Act
        _filter.OnException(_context);

        // Assert
        var response = _context.Result;

        response.Should().NotBeNull();
        var concreteResponse = response as ObjectResult;
        concreteResponse.Should().NotBeNull();
        concreteResponse.StatusCode.Should().Be((int)HttpStatusCode.Forbidden);
        GetMessage(concreteResponse.Value!).Should().Be("Permission denied.");
        GetDetails(concreteResponse.Value!).Should().Be(exception.Message);
    }

    [TestMethod]
    public void OnException_WhenExceptionIsArgumentNullException_ShouldReturnBadRequest()
    {
        // Arrange
        var exception = new ArgumentNullException($"test param", "Argument is null");
        _context.Exception = exception;

        // Act
        _filter.OnException(_context);

        // Assert
        var response = _context.Result;

        response.Should().NotBeNull();
        var concreteResponse = response as ObjectResult;
        concreteResponse.Should().NotBeNull();
        concreteResponse.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);
        GetMessage(concreteResponse.Value!).Should().Be("One of the arguments provided is invalid.");
        GetDetails(concreteResponse.Value!).Should().Be(exception.Message);
    }

    #region auxiliary methods

    private static string GetMessage(object response)
    {
        return response.GetType().GetProperty("Message")?.GetValue(response) as string ?? string.Empty;
    }

    private static string GetDetails(object response)
    {
        return response.GetType().GetProperty("Details")?.GetValue(response) as string ?? string.Empty;
    }

    #endregion
}
