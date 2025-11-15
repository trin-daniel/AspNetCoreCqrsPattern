using AspNetCoreCqrsPattern.Application.Abstractions;
using AspNetCoreCqrsPattern.Infrastructure.Data.Context;
using AspNetCoreCqrsPattern.Infrastructure.Data.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AspNetCoreCqrsPattern.Infrastructure.Data.Services;

public class DatabaseInitializer(AppDbContext context, IServiceProvider provider, ILogger<DatabaseInitializer> logger)
    : IDatabaseInitializer
{
    public async Task InitializeAsync()
    {
        try
        {
            logger.LogInformation("Verificando conexão com o banco de dados...");
            if ((await context.Database.GetPendingMigrationsAsync()).Any())
            {
                logger.LogInformation("Aplicando migrations pendentes...");
                await context.Database.MigrateAsync();
            }

            logger.LogInformation("Executando seeding de dados...");
            var dataSeeder = new DataSeeder(provider);
            await dataSeeder.SeedAllAsync();

            logger.LogInformation("Banco de dados inicializado com sucesso!");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao inicializar o banco de dados");
            throw;
        }
    }
}