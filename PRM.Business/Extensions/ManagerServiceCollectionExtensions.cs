using Microsoft.Extensions.DependencyInjection;
using PRM.Business.Interfaces.Services;
using PRM.Business.Services;
using PRM.Business.Services.Manager;

namespace PRM.Business.Extensions;

public static class ManagerServiceCollectionExtensions
{
    public static IServiceCollection AddPrmManagerServices(this IServiceCollection services)
    {
        services.AddScoped<IManagerAccessValidator, ManagerAccessValidator>();
        services.AddScoped<IManagerAllocationService, ManagerAllocationService>();
        services.AddScoped<IManagerTimesheetService, ManagerTimesheetService>();
        services.AddScoped<ManagerDashboardService>();
        services.AddScoped<ManagerProjectQueryService>();
        services.AddScoped<ManagerSkillMatchService>();
        services.AddScoped<ManagerTeamBuildService>();
        services.AddScoped<IManagerService, ManagerService>();
        return services;
    }
}
