using System.Diagnostics.CodeAnalysis;
using DeviceImporter.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ModeloValidador.Abstracciones;
using SmartHome.BusinessLogic.Companies;
using SmartHome.BusinessLogic.Companies.Repositories;
using SmartHome.BusinessLogic.Companies.Services;
using SmartHome.BusinessLogic.Devices;
using SmartHome.BusinessLogic.Homes.Repositories;
using SmartHome.BusinessLogic.Homes.Services;
using SmartHome.BusinessLogic.Sessions.Repositories;
using SmartHome.BusinessLogic.Users.Repositories;
using SmartHome.BusinessLogic.Users.Services;
using SmartHome.BusinessLogic.Utility.AssemblyLoaders;
using SmartHome.Persistence;
using SmartHome.Persistence.Repositories;
using SmartHome.WebApi.Filters;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ControllerExceptionFilter>();
});

var services = builder.Services;
var configuration = builder.Configuration;

var smartHomeConnectionString = configuration.GetConnectionString("SmartHome");
if (string.IsNullOrEmpty(smartHomeConnectionString))
{
    throw new InvalidOperationException("SmartHome connection string is missing");
}

services.AddDbContext<DbContext, SmartHomeDbContext>(options =>
{
    options.UseLazyLoadingProxies();
    options.UseSqlServer(smartHomeConnectionString,
        sqlOptions => sqlOptions.EnableRetryOnFailure());

    options.ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
});

// Register repositories
services.AddScoped<IHomeRepository, HomeRepository>();
services.AddScoped<IUserRepository, UserRepository>();
services.AddScoped<IDeviceRepository, DeviceRepository>();
services.AddScoped<ISessionRepository, SessionRepository>();
services.AddScoped<ICompanyRepository, CompanyRepository>();
services.AddScoped<IRoleRepository, RoleRepository>();

// Register services
services.AddScoped<IHomeService, HomeService>();
services.AddScoped<IUserService, UserService>();
services.AddScoped<IDeviceService, DeviceService>();
services.AddScoped<ICompanyService, CompanyService>();

// Register filters
services.AddScoped<ControllerExceptionFilter>();

// Register MemoryCache
services.AddMemoryCache();

// Register AssemblyLoader
services.AddScoped<IAssemblyLoader<IModeloValidador>, AssemblyLoader<IModeloValidador>>(_ =>
{
    var path = configuration["AssembliesPath"];
    if (string.IsNullOrEmpty(path))
    {
        throw new InvalidOperationException("Assemblies path is missing");
    }

    return new AssemblyLoader<IModeloValidador>(path);
});
services.AddScoped<IAssemblyLoader<IDeviceImporter>, AssemblyLoader<IDeviceImporter>>(_ =>
{
    var path = configuration["AssembliesPath"];
    if (string.IsNullOrEmpty(path))
    {
        throw new InvalidOperationException("Assemblies path is missing");
    }

    return new AssemblyLoader<IDeviceImporter>(path);
});

// Add CORS policy for Angular Frontend
builder.Services.AddCors(options =>
{
    var url = configuration["FrontendUrl"];
    if (string.IsNullOrEmpty(url))
    {
        throw new InvalidOperationException("Frontend URL is missing");
    }

    options.AddPolicy(url, policy =>
    {
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var app = builder.Build();

app.UseCors("AllowAngularApp");

app.UseAuthorization();

app.MapControllers();

app.Run();

[ExcludeFromCodeCoverage]
public partial class Program
{
}
