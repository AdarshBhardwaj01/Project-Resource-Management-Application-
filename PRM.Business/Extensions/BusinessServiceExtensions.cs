using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PRM.Business.Interfaces.Services;
using PRM.Business.Mappings;
using PRM.Business.Services;
using PRM.Common.Constants;

namespace PRM.Business.Extensions;

public static class BusinessServiceExtensions
{
    public static IServiceCollection AddPrmBusinessServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));
        services.AddAutoMapper(typeof(AuthMappingProfile).Assembly);
        services.AddPrmAiServices();
        services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IResourceService, ResourceService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IAllocationService, AllocationService>();
        services.AddScoped<ISystemConfigService, SystemConfigService>();
        services.AddScoped<IEmployeeStatusSchedulerService, EmployeeStatusSchedulerService>();
        services.AddScoped<IPrmSchedulerService, PrmSchedulerService>();
        services.AddScoped<ITimesheetSchedulerService, TimesheetSchedulerService>();
        services.AddScoped<ISmtpEmailSender, SmtpEmailSender>();
        services.AddScoped<IEmailNotificationService, SmtpEmailNotificationService>();
        services.AddPrmManagerServices();
        services.AddScoped<IEmployeePortalService, EmployeePortalService>();
        return services;
    }
}
