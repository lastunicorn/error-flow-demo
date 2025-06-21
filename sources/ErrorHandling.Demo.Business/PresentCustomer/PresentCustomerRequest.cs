using MediatR;

namespace ErrorHandling.Demo.Application.PresentCustomer;

public class PresentCustomerRequest : IRequest<PresentCustomerResponse>
{
    public Guid CustomerId { get; set; }
}