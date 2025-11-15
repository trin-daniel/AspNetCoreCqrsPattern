using AspNetCoreCqrsPattern.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AspNetCoreCqrsPattern.Infrastructure.Data.Context;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Member> Members { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}