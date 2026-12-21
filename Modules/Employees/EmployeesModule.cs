using Backend.Modules.Employees.Repositories;
using Backend.Modules.Employees.Services;

namespace Backend.Modules.Employees;

public static class EmployeesModule
{
    public static IServiceCollection AddEmployeesModule(this IServiceCollection services)
    {
        services.AddScoped<EmployeeRepository>();
        services.AddScoped<EmployeeService>();
        return services;
    }
}
