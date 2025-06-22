using DustInTheWind.AspNetCore.ErrorHandling.Demo.Domain;
using System.Collections.ObjectModel;

namespace DustInTheWind.AspNetCore.ErrorHandling.Demo.Adapters.DataAccess.Db;

internal class CustomerDatabaseCollection : Collection<Customer>
{
    public CustomerDatabaseCollection()
    {
        foreach (Customer customer in GenerateInitialData())
            Items.Add(customer);
    }

    private CustomerDatabaseCollection(IEnumerable<Customer> customers)
    {
        foreach (Customer customer in customers)
            Items.Add(customer);
    }

    private static IEnumerable<Customer> GenerateInitialData()
    {
        yield return new Customer
        {
            Id = new Guid("2C2BD124-6163-4B30-8289-2F28AEAD0295"),
            Name = "John Doe",
            Email = "john.doe.@example.com"
        };

        yield return new Customer
        {
            Id = new Guid("87EFD32D-24B8-482D-BD94-C5A5696F2524"),
            Name = "Jane Smith",
            Email = "jane.smith@example.com"
        };

        yield return new Customer
        {
            Id = new Guid("D792EF04-A75B-4CD2-8E1C-59BE9E086B6C"),
            Name = "Alice Johnson",
            Email = "alice.johnson@example.com"
        };
    }

    public CustomerDatabaseCollection Clone()
    {
        IEnumerable<Customer> clonedItems = Items
            .Select(customer => new Customer
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email
            });

        return new CustomerDatabaseCollection(clonedItems);
    }
}