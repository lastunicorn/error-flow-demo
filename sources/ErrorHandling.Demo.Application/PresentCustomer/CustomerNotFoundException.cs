namespace DustInTheWind.AspNetCore.ErrorHandling.Demo.Application.PresentCustomer;

[Serializable]
public class CustomerNotFoundException : Exception
{
    private const string DefaultMessage = "Customer with ID {0} was not found in the database.";

    public CustomerNotFoundException(Guid id)
        : base(string.Format(DefaultMessage, id))
    {
    }
}