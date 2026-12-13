using ATM.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Linq;

namespace ATM.Api.IntegrationTests;

public class ApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // 1. Removemos la configuración de BD original
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<AtmDbContext>));

            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // 2. Usamos un archivo físico temporal para evitar que se borre la BD en memoria
            services.AddDbContext<AtmDbContext>(options =>
            {
                options.UseSqlite("Data Source=integration_test.db");
            });

            // 3. Creamos la BD limpia y aplicamos el SeedData
            var sp = services.BuildServiceProvider();
            using (var scope = sp.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AtmDbContext>();
                db.Database.EnsureDeleted(); // Borra si quedó algo de una prueba anterior
                db.Database.EnsureCreated();
            }
        });
    }
}