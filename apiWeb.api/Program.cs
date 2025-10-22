using apiWeb.Application.Services;
using apiWeb.Domain.Models;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

//Inyección de dependencias
builder.Services.AddSingleton<CustomerService>();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/getCustomers", (CustomerService service) =>
{
    return Results.Ok(service.GetAll());
});

app.MapPost("/createCustomer", ([FromBody] Customer customer, [FromServices] CustomerService service) =>
{
    var create = service.Add(customer);
    return Results.Created($"/customer/{customer.Id}", create);
}); 

app.MapPut("/updateCustomer", ([FromBody] Customer customer, [FromServices] CustomerService service) =>
{
    service.Update(customer);
    return Results.NoContent();
});

app.MapDelete("/deleteCustomer", ([FromBody] Customer customer, [FromServices] CustomerService service) =>
{
    service.Delete(customer.Id);
    return Results.NoContent();
});



app.MapGet("/weatherforecast", () => 
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
