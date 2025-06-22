using DustInTheWind.AspNetCore.ErrorHandling.Demo.Adapters.DataAccess.Db;
using DustInTheWind.AspNetCore.ErrorHandling.Demo.Domain;
using DustInTheWind.AspNetCore.ErrorHandling.Demo.Ports.DataAccess;

namespace DustInTheWind.AspNetCore.ErrorHandling.Demo.Adapters.DataAccess;

internal class CustomerRepository : ICustomerRepository
{
    private readonly Database database;

    internal CustomerRepository(Database database)
    {
        this.database = database ?? throw new ArgumentNullException(nameof(database));
    }

    public Task<Customer> Get(Guid id)
    {
        Customer customer = database.Customers
            .FirstOrDefault(x => x.Id == id);

        return Task.FromResult(customer);
    }

    public Task Add(Customer customer)
    {
        if (customer is null)
            return Task.CompletedTask;

        if (customer.Id == Guid.Empty)
            customer.Id = Guid.NewGuid();

        database.Customers.Add(customer);

        return Task.CompletedTask;
    }
}