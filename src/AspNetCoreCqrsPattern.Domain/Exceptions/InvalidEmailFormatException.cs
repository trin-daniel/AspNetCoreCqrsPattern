namespace AspNetCoreCqrsPattern.Domain.Exceptions;

public sealed class InvalidEmailFormatException()
    : EmailAddressException("O formato do endereço de e-mail é inválido");