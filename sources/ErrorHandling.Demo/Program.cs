using DustInTheWind.AspNetCore.ErrorHandling.Demo.Adapters.DataAccess;
using DustInTheWind.AspNetCore.ErrorHandling.Demo.Application.PresentCustomer;
using DustInTheWind.AspNetCore.ErrorHandling.Demo.Ports.DataAccess;
using DustInTheWind.AspNetCore.ErrorHandling.Demo.Presentation.Controllers;
using DustInTheWind.AspNetCore.ErrorHandling.Demo.Presentation.ErrorHandlers;
using DustInTheWind.ErrorHandling.AspNetCore;
using DustInTheWind.ErrorHandling.AspNetCore.DependencyInjection;
using System.Reflection;

namespace DustInTheWind.AspNetCore.ErrorHandling.Demo;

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

        builder.Services.AddErrorHandling(configuration =>
        {
            configuration
                .AddErrorHandlersFromAssembly(presentationAssembly)
                .AddDefaultErrorHandler(typeof(DefaultErrorHandler));
        });

        builder.Services.AddMediatR(configuration =>
        {
            Assembly useCaseAssembly = typeof(PresentCustomerRequest).Assembly;
            configuration.RegisterServicesFromAssembly(useCaseAssembly);
        });

        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

        var app = builder.Build();

        app.UseErrorHandlers();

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
