using DustInTheWind.AspNetCore.ErrorHandling.Demo.Application.CreateCustomer;
using DustInTheWind.AspNetCore.ErrorHandling.Demo.Application.PresentCustomer;
using DustInTheWind.AspNetCore.ErrorHandling.Demo.Presentation.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DustInTheWind.AspNetCore.ErrorHandling.Demo.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerController : ControllerBase
{
    private readonly IMediator mediator;

    public CustomerController(IMediator mediator)
    {
        this.mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [HttpGet]
    public async Task<GetCustomerResponseDto> GetCustomer(Guid id)
    {
        PresentCustomerRequest request = new()
        {
            CustomerId = id
        };

        PresentCustomerResponse response = await mediator.Send(request);

        return new GetCustomerResponseDto(response.Customer);
    }

    [HttpPost]
    public async Task<CreateCustomerResponseDto> CreateCustomer(CreateCustomerRequestDto createCustomerRequestDto)
    {
        CreateCustomerRequest request = new()
        {
            Name = createCustomerRequestDto.Name,
            Email = createCustomerRequestDto.Email
        };

        CreateCustomerResponse response = await mediator.Send(request);

        return new CreateCustomerResponseDto(response.CustomerId);
    }
}
