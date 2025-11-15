using AspNetCoreCqrsPattern.Application.Commands;
using AspNetCoreCqrsPattern.Domain.Enums;
using FluentValidation;

namespace AspNetCoreCqrsPattern.Application.Validation;

public class UpdateMemberCommandValidator : AbstractValidator<UpdateMemberCommand>
{
    public UpdateMemberCommandValidator()
    {
        RuleFor(command => command.MemberId).NotEmpty().WithMessage("É necessário fornecer o identificador do membro.");
        RuleFor(command => command.FirstName).NotEmpty().WithMessage("O primeiro nome é obrigatório.").Length(4, 50)
            .WithMessage("O primeiro nome deve ter entre 4 e 50 caracteres.");
        RuleFor(command => command.LastName).NotEmpty().WithMessage("O sobrenome é obrigatório.").Length(4, 50)
            .WithMessage("O sobrenome deve ter entre 4 e 50 caracteres.");
        RuleFor(command => command.Gender).IsEnumName(typeof(Gender), caseSensitive: false)
            .WithMessage("O gênero deve ser Masculino, Feminino ou Outro.");
        RuleFor(command => command.Email).NotEmpty().WithMessage("O endereço de e-mail é obrigatório.").EmailAddress()
            .WithMessage("O formato do endereço de e-mail fornecido é inválido.");
    }
}