using AspNetCoreCqrsPattern.Application.Abstractions;
using AspNetCoreCqrsPattern.Domain.Entities;
using AspNetCoreCqrsPattern.Domain.Enums;
using AspNetCoreCqrsPattern.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AspNetCoreCqrsPattern.Infrastructure.Data.Seeders;

public class MembersSeeder(AppDbContext context) : IDataSeeder
{
    public int Order => 1;

    public async Task SeedAsync()
    {
        if (await context.Members.AnyAsync())
        {
            return;
        }

        var members = new[]
        {
            Member.Create(Guid.Parse("a1b2c3d4-1234-5678-9101-abcdef123456"), "João", "Silva", Gender.Male,
                "joao.silva@empresa.com"),
            Member.Create(Guid.Parse("b2c3d4e5-2345-6789-0123-bcdef1234567"), "Maria", "Santos", Gender.Female,
                "maria.santos@universidade.edu"),
            Member.Create(Guid.Parse("c3d4e5f6-3456-7890-1234-cdef12345678"), "Carlos", "Oliveira", Gender.Male,
                "carlos.oliveira@tech.com"),
            Member.Create(Guid.Parse("d4e5f6a7-4567-8901-2345-def123456789"), "Ana", "Costa", Gender.Female,
                "ana.costa@startup.com"),
            Member.Create(Guid.Parse("e5f6a7b8-5678-9012-3456-ef1234567890"), "Pedro", "Ribeiro", Gender.Male,
                "pedro.ribeiro@exemplo.com"),
            Member.Create(Guid.Parse("f6a7b8c9-6789-0123-4567-f12345678901"), "Juliana", "Almeida",
                Gender.Female,
                "juliana.almeida@antiga.com"),
            Member.Create(Guid.Parse("a7b8c9d0-7890-1234-5678-012345678912"), "Alex", "Taylor", Gender.Other,
                "alex.taylor@company.com"),
            Member.Create(Guid.Parse("b8c9d0e1-8901-2345-6789-123456789023"), "Jean-Luc", "Picard", Gender.Male,
                "picard@enterprise.org"),
            Member.Create(Guid.Parse("c9d0e1f2-9012-3456-7890-234567890134"), "Fernanda", "Costa e Silva",
                Gender.Female, "fernanda.cs@corporation.com"),
            Member.Create(Guid.Parse("d0e1f2a3-0123-4567-8901-345678901245"), "Ricardo", "Müller", Gender.Male,
                "ricardo.muller@global.com"),
            Member.Create(Guid.Parse("e1f2a3b4-1234-5678-9101-456789012356"), "Patricia", "Lima", Gender.Female,
                "patricia.lima@health.com"),
            Member.Create(Guid.Parse("f2a3b4c5-2345-6789-0123-567890123467"), "Roberto", "Ferreira",
                Gender.Male,
                "roberto.ferreira@finance.com"),
            Member.Create(Guid.Parse("a3b4c5d6-3456-7890-1234-678901234578"), "Camila", "Rodrigues",
                Gender.Female,
                "camila.rodrigues@edu.com"),
            Member.Create(Guid.Parse("b4c5d6e7-4567-8901-2345-789012345689"), "Marcos", "Santana", Gender.Male,
                "marcos.santana@sports.com"),
            Member.Create(Guid.Parse("c5d6e7f8-5678-9012-3456-890123456790"), "Isabela", "Martins",
                Gender.Female,
                "isabela.martins@art.com"),
            Member.Create(Guid.Parse("d6e7f8a9-6789-0123-4567-901234567801"), "Rafael", "Nunes", Gender.Male,
                "rafael.nunes@tech.com"),
            Member.Create(Guid.Parse("e7f8a9b0-7890-1234-5678-012345678912"), "Larissa", "Cavalcanti",
                Gender.Female,
                "larissa.cavalcanti@law.com"),
            Member.Create(Guid.Parse("f8a9b0c1-8901-2345-6789-123456789023"), "Bruno", "Costa", Gender.Male,
                "bruno.costa@music.com"),
            Member.Create(Guid.Parse("a9b0c1d2-9012-3456-7890-234567890134"), "Gabriela", "Souza",
                Gender.Female,
                "gabriela.souza@fashion.com"),
            Member.Create(Guid.Parse("b0c1d2e3-0123-4567-8901-345678901245"), "Diego", "Alves", Gender.Male,
                "diego.alves@games.com"),
            Member.Create(Guid.Parse("c1d2e3f4-1234-5678-9101-456789012356"), "Amanda", "Rocha", Gender.Female,
                "amanda.rocha@beauty.com"),
            Member.Create(Guid.Parse("d2e3f4a5-2345-6789-0123-567890123467"), "Thiago", "Carvalho", Gender.Male,
                "thiago.carvalho@auto.com"),
            Member.Create(Guid.Parse("e3f4a5b6-3456-7890-1234-678901234578"), "Vanessa", "Melo", Gender.Female,
                "vanessa.melo@travel.com"),
            Member.Create(Guid.Parse("f4a5b6c7-4567-8901-2345-789012345689"), "Felipe", "Barbosa", Gender.Male,
                "felipe.barbosa@food.com"),
            Member.Create(Guid.Parse("a5b6c7d8-5678-9012-3456-890123456790"), "Carolina", "Teixeira",
                Gender.Female,
                "carolina.teixeira@design.com"),
            Member.Create(Guid.Parse("b6c7d8e9-6789-0123-4567-901234567801"), "Leonardo", "Pereira",
                Gender.Male,
                "leonardo.pereira@eng.com"),
            Member.Create(Guid.Parse("c7d8e9f0-7890-1234-5678-012345678912"), "Tatiane", "Lopes", Gender.Female,
                "tatiane.lopes@med.com"),
            Member.Create(Guid.Parse("d8e9f0a1-8901-2345-6789-123456789023"), "Rodrigo", "Xavier", Gender.Male,
                "rodrigo.xavier@sci.com"),
            Member.Create(Guid.Parse("e9f0a1b2-9012-3456-7890-234567890134"), "Bianca", "Correia",
                Gender.Female,
                "bianca.correia@eco.com"),
            Member.Create(Guid.Parse("f0a1b2c3-0123-4567-8901-345678901245"), "André", "Dias", Gender.Male,
                "andre.dias@consulting.com")
        };

        await context.Members.AddRangeAsync(members);
        await context.SaveChangesAsync();
    }
}