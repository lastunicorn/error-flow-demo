namespace DustInTheWind.AspNetCore.ErrorHandling.Demo.Ports.DataAccess;

public interface IUnitOfWork
{
    ICustomerRepository CustomerRepository { get; }

    Task SaveChanges();
}
