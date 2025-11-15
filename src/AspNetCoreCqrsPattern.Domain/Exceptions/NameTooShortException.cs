namespace AspNetCoreCqrsPattern.Domain.Exceptions;

public sealed class NameTooShortException(int minimumLength)
    : NameException($"O primeiro nome deve ter no mínimo {minimumLength} caracteres.");