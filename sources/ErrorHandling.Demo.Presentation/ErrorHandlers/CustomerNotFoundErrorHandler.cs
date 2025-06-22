using DustInTheWind.AspNetCore.ErrorHandling.Demo.Application.PresentCustomer;
using DustInTheWind.AspNetCore.ErrorHandling.Demo.Presentation.Models;
using DustInTheWind.ErrorHandling.AspNetCore;
using System.Net;

namespace DustInTheWind.AspNetCore.ErrorHandling.Demo.Presentation.ErrorHandlers;

public class CustomerNotFoundErrorHandler : JsonErrorHandler<CustomerNotFoundException, ErrorResponseDto>
{
    protected override HttpStatusCode HttpStatusCode => HttpStatusCode.NotFound;

    protected override ErrorResponseDto BuildHttpResponseBody(CustomerNotFoundException ex)
    {
        return new ErrorResponseDto
        {
            ErrorCode = 100,
            ErrorMessage = ex.Message
        };
    }
}