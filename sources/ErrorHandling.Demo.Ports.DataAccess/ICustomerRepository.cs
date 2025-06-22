using DustInTheWind.AspNetCore.ErrorHandling.Demo.Domain;

namespace DustInTheWind.AspNetCore.ErrorHandling.Demo.Ports.DataAccess;

public interface ICustomerRepository
{
    Task<Customer> Get(Guid id);

    Task Add(Customer customer);
}
