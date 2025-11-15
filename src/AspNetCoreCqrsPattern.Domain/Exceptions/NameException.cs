namespace AspNetCoreCqrsPattern.Domain.Exceptions;

public abstract class NameException(string message) : DomainException(message);