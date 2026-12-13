using ATM.Api.Filters;
using ATM.Api.Middleware;
using ATM.Api.Validators;
using ATM.Application.Services;
using ATM.Infrastructure;
using ATM.Infrastructure.Persistence;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar Base de Datos (SQLite)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? "Data Source=atm.db";
builder.Services.AddInfrastructure(connectionString);

// 2. Registrar Servicios de Aplicación
builder.Services.AddScoped<AccountService>();

// 3. Configurar FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<DepositRequestValidator>();

// 4. Configurar CORS (Para Angular)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// 5. Configurar Controladores e inyectar el Filtro de Validación
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
});

// 6. Configurar OpenAPI Nativo de .NET 10
builder.Services.AddOpenApi();

var app = builder.Build();

// 7. Middleware Global de Errores
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 8. Mapear OpenAPI (Genera el JSON para Postman)
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngular");
app.UseAuthorization();
app.MapControllers();

// 9. Crear la Base de Datos
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AtmDbContext>();
    dbContext.Database.EnsureCreated();
}

app.Run();
public partial class Program { }