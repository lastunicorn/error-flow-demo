using ErrorHandling.Demo.Domain;

namespace ErrorHandling.Demo.Ports.DataAccess;

public interface IUnitOfWork
{
    ICustomerRepository CustomerRepository { get; }

    Task SaveChanges();
}
