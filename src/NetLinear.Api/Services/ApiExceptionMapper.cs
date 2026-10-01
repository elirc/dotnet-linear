using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetLinear.Application.Common;
using NetLinear.Domain.Common;

namespace NetLinear.Api.Services;

public static class ApiExceptionMapper
{
    public static ProblemDetails Map(Exception? error, string traceId)
    {
        var status = error switch
        {
            ValidationException or DomainException => StatusCodes.Status400BadRequest,
            NotFoundException => StatusCodes.Status404NotFound,
            ForbiddenException => StatusCodes.Status403Forbidden,
            ConcurrencyConflictException or DbUpdateConcurrencyException => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };
        return new ProblemDetails
        {
            Status = status,
            Title = status == 500 ? "Internal server error" : "Request could not be completed",
            Detail = status == 500 ? "An unexpected error occurred." :
                status == 409 ? "The record changed. Refresh and retry." : error?.Message,
            Instance = traceId
        };
    }
}
