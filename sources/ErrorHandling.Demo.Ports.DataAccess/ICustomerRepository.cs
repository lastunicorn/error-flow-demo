using ErrorHandling.Demo.Domain;

namespace ErrorHandling.Demo.Ports.DataAccess;

public interface ICustomerRepository
{
    Task<Customer> Get(Guid id);

    Task Add(Customer customer);
}
