using Backend.Data;
using Backend.Modules.Attendances;
using Backend.Modules.Auth;
using Backend.Modules.Departments;
using Backend.Modules.Employees;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options => {
    options.AddPolicy("FrontEnd", (policy) => {
        policy
        .WithOrigins("http://localhost:5173")
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials();
    });
});
builder.Services.AddControllers();
builder.Services.AddAuthModule(builder.Configuration);
builder.Services.AddDepartmentsModule();
builder.Services.AddEmployeesModule();
builder.Services.AddAttendancesModule();

builder.Services.AddDbContext<AppDbContext>((option) => {
    option.UseNpgsql(builder.Configuration.GetConnectionString("postgresConnection"));
});

var app = builder.Build();

app.UseCors("FrontEnd");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run("http://localhost:3000");
