
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Tarefas.Infrastructure.Persistence;

namespace Tarefas.Api.Tests.Infrastructure;

public sealed class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection =
        new("Data Source=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        // Fornece uma connection string para inicializar a API nos testes.
        builder.ConfigureAppConfiguration((context, configuration) =>
        {
            configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] =
                        "Data Source=:memory:"
                });
        });

        _connection.Open();

        builder.ConfigureServices(services =>
        {
            // Remove os registros originais do DbContext.
            services.RemoveAll<TarefasDbContext>();

            services.RemoveAll<DbContextOptions<TarefasDbContext>>();

            // Remove as configurações dos provedores anteriores.
            services.RemoveAll<
                IDbContextOptionsConfiguration<TarefasDbContext>>();

            // Registra SQLite para os testes.
            services.AddDbContext<TarefasDbContext>(options =>
            {
                options.UseSqlite(_connection);
            });
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.ConfigureHostConfiguration(configuration =>
        {
            configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] =
                        "Data Source=:memory:",

                    ["JWT:SecretKey"] =
                        Convert.ToBase64String(
                            System.Security.Cryptography.RandomNumberGenerator.GetBytes(64)),

                    ["JWT:ValidIssuer"] = "Tarefas.Api",
                    ["JWT:ValidAudience"] = "Tarefas.Client"
                });
        });

        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<TarefasDbContext>();

        db.Database.EnsureCreated();

        return host;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
            _connection.Dispose();
    }
}
