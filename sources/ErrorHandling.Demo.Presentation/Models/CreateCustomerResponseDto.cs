namespace DustInTheWind.AspNetCore.ErrorHandling.Demo.Presentation.Models;

public class CreateCustomerResponseDto
{
    public Guid CustomerId { get; set; }

    public CreateCustomerResponseDto(Guid customerId)
    {
        CustomerId = customerId;
    }
}