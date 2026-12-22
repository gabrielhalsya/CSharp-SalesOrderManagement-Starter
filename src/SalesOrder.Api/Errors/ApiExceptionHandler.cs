using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace SalesOrder.Api.Errors;

public sealed class ApiExceptionHandler(
    ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title, detail) = exception switch
        {
            DuplicateOrderNumberException => (StatusCodes.Status409Conflict, "Duplicate order number", exception.Message),
            CustomerNotFoundException => (StatusCodes.Status400BadRequest, "Invalid customer", exception.Message),
            ValidationException => (StatusCodes.Status400BadRequest, "Invalid sales order", exception.Message),
            SalesOrderNotFoundException => (StatusCodes.Status404NotFound, "Sales order not found", exception.Message),
            _ => (StatusCodes.Status500InternalServerError, "Unexpected server error", "The request could not be completed. Check the server logs for details.")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled API exception for {Path}", httpContext.Request.Path);
        }

        httpContext.Response.StatusCode = statusCode;
        await Results.Problem(
            statusCode: statusCode,
            title: title,
            detail: detail,
            instance: httpContext.Request.Path)
            .ExecuteAsync(httpContext);

        return true;
    }
}
