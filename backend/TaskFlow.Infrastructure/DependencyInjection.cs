using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskFlow.Application.Authentication;
using TaskFlow.Application.Notifications;
using TaskFlow.Application.Organizations;
using TaskFlow.Application.Projects;
using TaskFlow.Application.Teams;
using TaskFlow.Application.Tasks;
using TaskFlow.Infrastructure.Identity;
using TaskFlow.Infrastructure.Notifications;
using TaskFlow.Infrastructure.Organizations;
using TaskFlow.Infrastructure.Projects;
using TaskFlow.Infrastructure.Teams;
using TaskFlow.Infrastructure.Tasks;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<TaskFlowDbContext>(options =>
            options.UseNpgsql(connectionString));

        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = 12;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<TaskFlowDbContext>();

        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IOrganizationService, OrganizationService>();
        services.AddScoped<ITeamService, TeamService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<ISubtaskService, SubtaskService>();
        services.AddScoped<ITaskCommentService, TaskCommentService>();
        services.AddScoped<INotificationService, NotificationService>();

        return services;
    }
}
