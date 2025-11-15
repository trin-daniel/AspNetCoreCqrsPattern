namespace AspNetCoreCqrsPattern.Domain.Exceptions;

public sealed class NameTooLongException(int maximumLength)
    : NameException($"O primeiro nome deve ter no máximo {maximumLength} caracteres.");