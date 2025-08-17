using DustInTheWind.AspNetCore.ErrorHandling.Demo.Presentation.Models;
using DustInTheWind.ErrorFlow.AspNetCore;
using System.Net;

namespace DustInTheWind.AspNetCore.ErrorHandling.Demo.Presentation.ErrorHandlers;

public class DefaultErrorHandler : ErrorHandler<Exception, ErrorResponseDto>
{
    protected override HttpStatusCode HttpStatusCode => HttpStatusCode.InternalServerError;

    protected override ErrorResponseDto BuildHttpResponseBody(Exception ex)
    {
        return new ErrorResponseDto
        {
            ErrorCode = 0,
            ErrorMessage = "An unexpected error occurred. Please try again later."
        };
    }
}