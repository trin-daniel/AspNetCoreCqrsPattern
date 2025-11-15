namespace AspNetCoreCqrsPattern.Application.Abstractions;

public interface IDataSeeder
{
    int Order { get; }
    Task SeedAsync();
}