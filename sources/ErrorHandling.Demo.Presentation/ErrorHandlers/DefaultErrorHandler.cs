using DustInTheWind.AspNetCore.ErrorHandling.Demo.Presentation.Models;
using DustInTheWind.ErrorHandling.AspNetCore;
using System.Net;

namespace DustInTheWind.AspNetCore.ErrorHandling.Demo.Presentation.ErrorHandlers;

public class DefaultErrorHandler : JsonErrorHandler<Exception, ErrorResponseDto>
{
    protected override HttpStatusCode HttpStatusCode => HttpStatusCode.InternalServerError;

    protected override ErrorResponseDto BuildHttpResponseBody(Exception ex)
    {
        return new ErrorResponseDto
        {
            ErrorCode = 0,
            ErrorMessage = ex.Message
        };
    }
}