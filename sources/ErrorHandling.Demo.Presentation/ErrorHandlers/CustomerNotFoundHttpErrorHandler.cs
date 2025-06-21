using DustInTheWind.AspNetCore.ErrorHandling;
using ErrorHandling.Demo.Application.PresentCustomer;
using ErrorHandling.Demo.Presentation.Models;

namespace ErrorHandling.Demo.Presentation.ErrorHandlers;

public class CustomerNotFoundHttpErrorHandler : JsonHttpErrorResult<CustomerNotFoundException, ErrorResponseDto>
{
    protected override int StatusCode => 404;

    protected override ErrorResponseDto BuildBody(CustomerNotFoundException ex)
    {
        return new ErrorResponseDto
        {
            ErrorCode = 100,
            ErrorMessage = ex.Message
        };
    }
}