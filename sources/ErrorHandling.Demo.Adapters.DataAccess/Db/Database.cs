namespace DustInTheWind.AspNetCore.ErrorHandling.Demo.Adapters.DataAccess.Db;

internal class Database
{
    public static Database Instance { get; set; }

    static Database()
    {
        Instance = new Database();
    }

    public CustomerDatabaseCollection Customers { get; private set; } = new();

    public Database Clone()
    {
        return new Database()
        {
            Customers = Customers.Clone()
        };
    }
}
