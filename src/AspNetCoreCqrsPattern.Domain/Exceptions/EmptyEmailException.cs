namespace AspNetCoreCqrsPattern.Domain.Exceptions;

public sealed class EmptyEmailException(): EmailAddressException("O endereço de e-mail não pode estar vazio.");