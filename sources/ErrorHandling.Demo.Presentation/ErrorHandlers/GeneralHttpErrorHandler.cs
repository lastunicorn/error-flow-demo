using DustInTheWind.AspNetCore.ErrorHandling;
using ErrorHandling.Demo.Presentation.Models;

namespace ErrorHandling.Demo.Presentation.ErrorHandlers;

public class GeneralHttpErrorHandler : JsonHttpErrorResult<Exception, ErrorResponseDto>
{
    protected override int StatusCode => 500;

    protected override ErrorResponseDto BuildBody(Exception ex)
    {
        return new ErrorResponseDto
        {
            ErrorCode = 0,
            ErrorMessage = ex.Message
        };
    }
}