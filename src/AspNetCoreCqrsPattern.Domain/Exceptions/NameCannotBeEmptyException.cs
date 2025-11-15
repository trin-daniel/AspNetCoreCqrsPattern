namespace AspNetCoreCqrsPattern.Domain.Exceptions;

public sealed class NameCannotBeEmptyException(string message) : NameException(message);