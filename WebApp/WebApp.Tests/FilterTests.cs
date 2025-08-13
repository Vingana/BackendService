using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Collections.Generic;
using WebApp.Constants.Validation;
using WebApp.DTO;
using WebApp.Filters;
using Xunit;

namespace WebApp.Tests.Filters;

public class WrapResponseAttributeTests
{
    private static ResultExecutingContext CreateContext(ActionResult result)
    {
        var httpContext = new DefaultHttpContext();
        var routeData = new Microsoft.AspNetCore.Routing.RouteData();
        var actionDescriptor = new Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor();

        var actionContext = new ActionContext(httpContext, routeData, actionDescriptor);

        return new ResultExecutingContext(
            actionContext,
            new List<IFilterMetadata>(),
            result,
            controller: null
        );
    }

    [Fact]
    public void Should_Wrap_BadRequest_With_ValidationProblemDetails()
    {
        // Arrange
        var attribute = new WrapResponseAttribute();
        var validationErrors = new Dictionary<string, string[]>
        {
            { "Email", new[] { "Invalid email format" } },
            { "Password", new[] { "Required" } }
        };
        var validationProblemDetails = new ValidationProblemDetails(validationErrors);
        var context = CreateContext(new BadRequestObjectResult(validationProblemDetails));

        // Act
        attribute.OnResultExecuting(context);

        // Assert
        var objectResult = Assert.IsType<ObjectResult>(context.Result);
        var response = Assert.IsType<ApiResponse<object>>(objectResult.Value);
        Assert.False(response.Success);
        Assert.Equal(400, objectResult.StatusCode);
        Assert.Contains("Invalid email format", response.Errors);
        Assert.Contains("Required", response.Errors);
    }

    [Fact]
    public void Should_Wrap_BadRequest_With_StringMessage()
    {
        // Arrange
        var attribute = new WrapResponseAttribute();
        var context = CreateContext(new BadRequestObjectResult("Something went wrong"));

        // Act
        attribute.OnResultExecuting(context);

        // Assert
        var result = Assert.IsType<ObjectResult>(context.Result);
        var response = Assert.IsType<ApiResponse<object>>(result.Value);
        Assert.False(response.Success);
        Assert.Equal("Something went wrong", response.Message);
        Assert.Equal(400, result.StatusCode);
    }

    [Fact]
    public void Should_Wrap_NotFoundObjectResult()
    {
        // Arrange
        var attribute = new WrapResponseAttribute();
        var context = CreateContext(new NotFoundObjectResult("User not found"));

        // Act
        attribute.OnResultExecuting(context);

        // Assert
        var result = Assert.IsType<ObjectResult>(context.Result);
        var response = Assert.IsType<ApiResponse<object>>(result.Value);
        Assert.False(response.Success);
        Assert.Equal("User not found", response.Message);
        Assert.Equal(404, result.StatusCode);
    }

    [Fact]
    public void Should_Wrap_UnauthorizedResult()
    {
        // Arrange
        var attribute = new WrapResponseAttribute();
        var context = CreateContext(new UnauthorizedResult());

        // Act
        attribute.OnResultExecuting(context);

        // Assert
        var result = Assert.IsType<ObjectResult>(context.Result);
        var response = Assert.IsType<ApiResponse<object>>(result.Value);
        Assert.False(response.Success);
        Assert.Equal("Unauthorized", response.Message);
        Assert.Equal(401, result.StatusCode);
    }

    [Fact]
    public void Should_Wrap_ForbiddenResult()
    {
        // Arrange
        var attribute = new WrapResponseAttribute();
        var context = CreateContext(new ForbidResult());

        // Act
        attribute.OnResultExecuting(context);

        // Assert
        var result = Assert.IsType<ObjectResult>(context.Result);
        var response = Assert.IsType<ApiResponse<object>>(result.Value);
        Assert.False(response.Success);
        Assert.Equal("Forbidden", response.Message);
        Assert.Equal(403, result.StatusCode);
    }

    [Fact]
    public void Should_Wrap_ObjectResult_With_Error_Status()
    {
        // Arrange
        var attribute = new WrapResponseAttribute();
        var context = CreateContext(new ObjectResult("Some error occurred") { StatusCode = 500 });

        // Act
        attribute.OnResultExecuting(context);

        // Assert
        var result = Assert.IsType<ObjectResult>(context.Result);
        var response = Assert.IsType<ApiResponse<object>>(result.Value);
        Assert.False(response.Success);
        Assert.Equal("Some error occurred", response.Message);
        Assert.Equal(500, result.StatusCode);
    }

    [Fact]
    public void Should_Not_Wrap_If_Already_ApiResponse()
    {
        // Arrange
        var attribute = new WrapResponseAttribute();
        var apiResponse = ApiResponse<object>.Ok("ready");
        var context = CreateContext(new ObjectResult(apiResponse));

        // Act
        attribute.OnResultExecuting(context);

        // Assert
        var result = Assert.IsType<ObjectResult>(context.Result);
        Assert.Same(apiResponse, result.Value);
    }

    [Fact]
    public void Should_Wrap_SuccessfulObjectResult()
    {
        // Arrange
        var attribute = new WrapResponseAttribute();
        var context = CreateContext(new ObjectResult("data") { StatusCode = 200 });

        // Act
        attribute.OnResultExecuting(context);

        // Assert
        var result = Assert.IsType<ObjectResult>(context.Result);
        var response = Assert.IsType<ApiResponse<object>>(result.Value);
        Assert.True(response.Success);
        Assert.Equal("data", response.Data);
        Assert.Equal(200, result.StatusCode);
    }

    [Fact]
    public void Should_Wrap_EmptyResult_As_204()
    {
        // Arrange
        var attribute = new WrapResponseAttribute();
        var context = CreateContext(new EmptyResult());

        // Act
        attribute.OnResultExecuting(context);

        // Assert
        var result = Assert.IsType<StatusCodeResult>(context.Result);
        Assert.Equal(204, result.StatusCode);
    }
}