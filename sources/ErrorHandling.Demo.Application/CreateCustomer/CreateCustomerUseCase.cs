using DustInTheWind.AspNetCore.ErrorHandling.Demo.Domain;
using DustInTheWind.AspNetCore.ErrorHandling.Demo.Ports.DataAccess;
using MediatR;

namespace DustInTheWind.AspNetCore.ErrorHandling.Demo.Application.CreateCustomer;

public class CreateCustomerUseCase : IRequestHandler<CreateCustomerRequest, CreateCustomerResponse>
{
    public readonly IUnitOfWork unitOfWork;

    public CreateCustomerUseCase(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<CreateCustomerResponse> Handle(CreateCustomerRequest request, CancellationToken cancellationToken)
    {
        Customer customer = new()
        {
            Name = request.Name,
            Email = request.Email
        };

        await unitOfWork.CustomerRepository.Add(customer);

        await unitOfWork.SaveChanges();

        return new CreateCustomerResponse
        {
            CustomerId = customer.Id
        };
    }
}