using EduTrack.Application.Interfaces;
using EduTrack.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EduTrack.Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IStudentService, StudentService>();
        
        // Add FluentValidation here later
        
        return services;
    }
}
