using Microsoft.EntityFrameworkCore;
using SmartHome.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

var services = builder.Services;
var configuration = builder.Configuration;

var smartHomeConnectionString = configuration.GetConnectionString("SmartHome");
if (string.IsNullOrEmpty(smartHomeConnectionString))
{
    throw new InvalidOperationException("SmartHome connection string is missing");
}

services.AddDbContext<SmartHomeDbContext>(options =>
{
    options.UseSqlServer(smartHomeConnectionString);
});

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
