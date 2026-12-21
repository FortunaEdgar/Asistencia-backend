using Backend.Modules.Departments.Repositories;
using Backend.Modules.Departments.Services;

namespace Backend.Modules.Departments;

public static class DepartmentsModule
{
    public static IServiceCollection AddDepartmentsModule(this IServiceCollection services)
    {
        services.AddScoped<DepartmentRepository>();
        services.AddScoped<DepartmentService>();
        return services;
    }
}
