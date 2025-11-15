namespace AspNetCoreCqrsPattern.Application.Exceptions;

public class AlreadyExistsException(string message) : Exception(message);