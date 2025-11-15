using AspNetCoreCqrsPattern.Application.Commands;
using AspNetCoreCqrsPattern.Application.Exceptions;
using AspNetCoreCqrsPattern.Domain.Abstractions;
using AspNetCoreCqrsPattern.Domain.Entities;
using MediatR;

namespace AspNetCoreCqrsPattern.Application.Handlers;

public class DeleteMemberCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteMemberCommand, Member>
{
    public async Task<Member> Handle(DeleteMemberCommand request, CancellationToken cancellationToken)
    {
        var member = await unitOfWork.MemberRepo.GetMemberById(request.MemberId, cancellationToken);
        if (member is null)
        {
            throw new NotFoundException($"O membro com ID = '{request.MemberId}' não foi encontrado.");
        }

        unitOfWork.MemberRepo.DeleteMember(member);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return member;
    }
}