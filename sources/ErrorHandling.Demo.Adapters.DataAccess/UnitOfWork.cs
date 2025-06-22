using DustInTheWind.AspNetCore.ErrorHandling.Demo.Adapters.DataAccess.Db;
using DustInTheWind.AspNetCore.ErrorHandling.Demo.Ports.DataAccess;

namespace DustInTheWind.AspNetCore.ErrorHandling.Demo.Adapters.DataAccess;

public class UnitOfWork : IUnitOfWork
{
    private readonly Database database;

    private ICustomerRepository customerRepository;

    public ICustomerRepository CustomerRepository => customerRepository ??= new CustomerRepository(database);

    public UnitOfWork()
    {
        database = Database.Instance.Clone();
    }

    public Task SaveChanges()
    {
        Database.Instance = database;

        return Task.CompletedTask;
    }
}