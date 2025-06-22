using DustInTheWind.AspNetCore.ErrorHandling.Demo.Domain;

namespace DustInTheWind.AspNetCore.ErrorHandling.Demo.Application.PresentCustomer;

public class CustomerDto
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public string Email { get; set; }

    public static CustomerDto FromCustomer(Customer customer)
    {
        return new CustomerDto
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email
        };
    }
}