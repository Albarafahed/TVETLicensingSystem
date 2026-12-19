using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Services;
using TVETLicensing.Infrastructure.Persistence;
using TVETLicensing.Infrastructure.Repositories;


namespace TVETLicensing.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Configure ConnectionStrings:DefaultConnection in appsettings.json or user secrets.");

        services.AddDbContext<TvetDbContext>(options => options.UseSqlServer(connectionString));

        // Repositories & UnitOfWork
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IInstituteRepository, InstituteRepository>();
      
        // Application Services
     
        services.AddScoped<IInstituteService, InstituteService>();
     

        return services;
    }
}
