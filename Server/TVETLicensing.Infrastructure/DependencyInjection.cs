using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TVETLicensing.Application.Interfaces.Repository;
using TVETLicensing.Application.Interfaces.Service;
using TVETLicensing.Application.Services;
using TVETLicensing.Infrastructure.Persistence;
using TVETLicensing.Infrastructure.Repositories;
using TVETLicensing.Infrastructure.Security;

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
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<IInstituteRepository, InstituteRepository>();
        services.AddScoped<ITrainerRepository, TrainerRepository>();
        services.AddScoped<ITrainingProgramRepository, TrainingProgramRepository>();
        services.AddScoped<IInstituteProgramRepository, InstituteProgramRepository>();
        services.AddScoped<ITraineeRepository, TraineeRepository>();
        services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
        services.AddScoped<ICertificateRepository, CertificateRepository>();
        services.AddScoped<IFeeBondRepository, FeeBondRepository>();

        // Application Services
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IInstituteService, InstituteService>();
        services.AddScoped<ITrainerService, TrainerService>();
        services.AddScoped<ITrainingProgramService, TrainingProgramService>();
        services.AddScoped<IInstituteProgramService, InstituteProgramService>();
        services.AddScoped<ITraineeService, TraineeService>();
        services.AddScoped<IEnrollmentService, EnrollmentService>();
        services.AddScoped<ICertificateService, CertificateService>();
        services.AddScoped<IFeeBondService, FeeBondService>();

        // Security
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));
        services.AddScoped<ITokenService, TokenService>();

        return services;
    }
}
