using System.Reflection;
using AspNetCoreCqrsPattern.Application.Abstractions;
using AspNetCoreCqrsPattern.Application.Validation;
using AspNetCoreCqrsPattern.Domain.Abstractions;
using AspNetCoreCqrsPattern.Infrastructure.Data.Context;
using AspNetCoreCqrsPattern.Infrastructure.Data.Repositories;
using AspNetCoreCqrsPattern.Infrastructure.Data.Seeders;
using AspNetCoreCqrsPattern.Infrastructure.Data.Services;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AspNetCoreCqrsPattern.CrossCutting.IoC;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                builder => builder.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)
            )
        );
        services.AddScoped<IDatabaseInitializer, DatabaseInitializer>();
        services.AddScoped<IDataSeeder, MembersSeeder>();
        services.AddScoped<IMemberRepo, MemberRepo>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }

    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var handlers = AppDomain.CurrentDomain.Load("AspNetCoreCqrsPattern.Application");
        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssemblies(handlers);
            configuration.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddValidatorsFromAssembly(Assembly.Load("AspNetCoreCqrsPattern.Application"));
        return services;
    }
}