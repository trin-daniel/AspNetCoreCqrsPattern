using AspNetCoreCqrsPattern.Application.Commands;
using AspNetCoreCqrsPattern.Application.DTOs.Output;
using AspNetCoreCqrsPattern.Application.Exceptions;
using AspNetCoreCqrsPattern.Domain.Abstractions;
using AspNetCoreCqrsPattern.Domain.Enums;
using MediatR;

namespace AspNetCoreCqrsPattern.Application.Handlers;

public class UpdateMemberCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateMemberCommand, MemberOutputDTO>
{
    public async Task<MemberOutputDTO> Handle(UpdateMemberCommand request, CancellationToken cancellationToken)
    {
        var member = await unitOfWork.MemberRepo.GetMemberById(request.MemberId, cancellationToken);
        if (member is null)
        {
            throw new NotFoundException($"O membro com ID = '{request.MemberId}' não foi encontrado.");
        }

        var gender = Enum.Parse<Gender>(request.Gender);
        member.UpdateName(request.FirstName, request.LastName);
        member.UpdateEmail(request.Email);
        unitOfWork.MemberRepo.UpdateMember(member);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new MemberOutputDTO(
            member.Id,
            member.FirstName,
            member.LastName,
            member.Gender.ToString(),
            member.Email);
    }
}