using EduTrack.Application.Interfaces;
using EduTrack.Domain.Interfaces;
using EduTrack.Infrastructure.Persistence;
using EduTrack.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EduTrack.Infrastructure;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<IAcademicProgramRepository, AcademicProgramRepository>();
        
        services.AddTransient<IEmailService, Services.SmtpEmailService>();
        services.AddTransient<IPdfService, Services.PdfService>();
        services.AddTransient<IExcelImporter, Services.ExcelImporter>();
        services.AddTransient<IAiService, Services.OpenAiService>();

        return services;
    }
}
