using Backend.Modules.Attendances.Repositories;
using Backend.Modules.Attendances.Services;

namespace Backend.Modules.Attendances;

public static class AttendancesModule
{
    public static IServiceCollection AddAttendancesModule(this IServiceCollection services)
    {
        services.AddScoped<AttendanceRepository>();
        services.AddScoped<AttendanceService>();
        return services;
    }
}
