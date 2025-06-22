using MediatR;

namespace DustInTheWind.AspNetCore.ErrorHandling.Demo.Application.PresentCustomer;

public class PresentCustomerRequest : IRequest<PresentCustomerResponse>
{
    public Guid CustomerId { get; set; }
}