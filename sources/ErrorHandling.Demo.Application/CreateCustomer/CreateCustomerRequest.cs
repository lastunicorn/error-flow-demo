using MediatR;

namespace DustInTheWind.AspNetCore.ErrorHandling.Demo.Application.CreateCustomer;

public class CreateCustomerRequest : IRequest<CreateCustomerResponse>
{
    public string Name { get; set; }

    public string Email { get; set; }
}
