using DustInTheWind.AspNetCore.ErrorHandling.Demo.Domain;
using DustInTheWind.AspNetCore.ErrorHandling.Demo.Ports.DataAccess;
using MediatR;

namespace DustInTheWind.AspNetCore.ErrorHandling.Demo.Application.PresentCustomer;

internal class PresentCustomerUseCase : IRequestHandler<PresentCustomerRequest, PresentCustomerResponse>
{
    private readonly IUnitOfWork unitOfWork;

    public PresentCustomerUseCase(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<PresentCustomerResponse> Handle(PresentCustomerRequest request, CancellationToken cancellationToken)
    {
        Customer customer = await RetrieveCustomer(request);

        return new PresentCustomerResponse
        {
            Customer = CustomerDto.FromCustomer(customer)
        };
    }

    private async Task<Customer> RetrieveCustomer(PresentCustomerRequest request)
    {
        Customer customer = await unitOfWork.CustomerRepository.Get(request.CustomerId);

        if (customer is null)
            throw new CustomerNotFoundException(request.CustomerId);

        return customer;
    }
}