using ErrorHandling.Demo.Ports.DataAccess;

namespace ErrorHandling.Demo.Adapters.DataAccess;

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