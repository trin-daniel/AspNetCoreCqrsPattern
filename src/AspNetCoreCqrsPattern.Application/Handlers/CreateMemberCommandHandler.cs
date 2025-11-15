using AspNetCoreCqrsPattern.Application.Commands;
using AspNetCoreCqrsPattern.Application.DTOs.Output;
using AspNetCoreCqrsPattern.Application.Exceptions;
using AspNetCoreCqrsPattern.Domain.Abstractions;
using AspNetCoreCqrsPattern.Domain.Entities;
using AspNetCoreCqrsPattern.Domain.Enums;
using AspNetCoreCqrsPattern.Domain.Exceptions;
using MediatR;

namespace AspNetCoreCqrsPattern.Application.Handlers;

public class CreateMemberCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<CreateMemberCommand, MemberOutputDTO>
{
    public async Task<MemberOutputDTO> Handle(CreateMemberCommand request, CancellationToken cancellationToken)
    {
        var member = await unitOfWork.MemberRepo.GetMemberByEmail(request.Email, cancellationToken);
        if (member is not null)
        {
            throw new AlreadyExistsException("Já existe um membro com o endereço de e-mail que você forneceu.");
        }

        var result = Enum.TryParse<Gender>(request.Gender , out var gender);
        if (!result)
        {
            throw new GenderException("Não foi possível converter o valor da propriedade gênero.");
        }
        var newMember = Member.Create(
            Guid.NewGuid(),
            request.FirstName,
            request.LastName,
            gender,
            request.Email
        );
        unitOfWork.MemberRepo.AddMember(newMember);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new MemberOutputDTO(newMember.Id, newMember.FirstName, newMember.LastName, newMember.Gender.ToString(),
            newMember.Email);
    }
}