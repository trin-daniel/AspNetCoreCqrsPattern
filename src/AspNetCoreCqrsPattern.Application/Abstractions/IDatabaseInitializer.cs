namespace AspNetCoreCqrsPattern.Application.Abstractions;

public interface IDatabaseInitializer
{
    Task InitializeAsync();
}