using ErrorHandling.Demo.Application.PresentCustomer;

namespace ErrorHandling.Demo.Presentation.Models;

public class GetCustomerResponseDto
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public string Email { get; set; }

    public GetCustomerResponseDto(CustomerDto customer)
    {
        Id = customer.Id;
        Name = customer.Name;
        Email = customer.Email;
    }
}