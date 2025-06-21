using DustInTheWind.AspNetCore.ErrorHandling;
using ErrorHandling.Demo.Adapters.DataAccess;
using ErrorHandling.Demo.Application.PresentCustomer;
using ErrorHandling.Demo.Ports.DataAccess;
using ErrorHandling.Demo.Presentation.Controllers;
using System.Reflection;

namespace ErrorHandling.Demo;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        Assembly presentationAssembly = typeof(CustomerController).Assembly;

        builder.Services.AddControllers().AddApplicationPart(presentationAssembly);
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddErrorResults(presentationAssembly);

        builder.Services.AddMediatR(configuration =>
        {
            Assembly useCaseAssembly = typeof(PresentCustomerRequest).Assembly;
            configuration.RegisterServicesFromAssembly(useCaseAssembly);
        });

        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

        var app = builder.Build();

        app.UseExceptionHandlers();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();


        app.MapControllers();

        app.Run();
    }
}
