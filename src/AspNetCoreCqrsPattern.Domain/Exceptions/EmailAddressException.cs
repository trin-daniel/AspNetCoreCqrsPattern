namespace AspNetCoreCqrsPattern.Domain.Exceptions;

public abstract class EmailAddressException(string message) : DomainException(message);