using AspNetCoreCqrsPattern.Application.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace AspNetCoreCqrsPattern.Infrastructure.Data.Seeders
{
    public class DataSeeder(IServiceProvider serviceProvider)
    {
        public async Task SeedAllAsync()
        {
            using var scope = serviceProvider.CreateScope();
            var seeders = scope.ServiceProvider
                .GetServices<IDataSeeder>()
                .OrderBy(s => s.Order)
                .ToList();
            foreach (var seeder in seeders)
            {
                await seeder.SeedAsync();
            }
        }
    }
}