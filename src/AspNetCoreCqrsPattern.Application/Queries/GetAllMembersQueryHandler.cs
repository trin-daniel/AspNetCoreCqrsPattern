using AspNetCoreCqrsPattern.Application.DTOs.Output;
using AspNetCoreCqrsPattern.Application.Exceptions;
using AspNetCoreCqrsPattern.Domain.Abstractions;
using MediatR;

namespace AspNetCoreCqrsPattern.Application.Queries;

public class GetAllMembersQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetAllMembersQuery, IEnumerable<MemberOutputDTO>>
{
    public async Task<IEnumerable<MemberOutputDTO>> Handle(GetAllMembersQuery request,
        CancellationToken cancellationToken)
    {
        var members = await unitOfWork.MemberRepo.GetAllMembers(cancellationToken);
        if (members is null)
        {
            throw new NotFoundException("Nenhum membro foi encontrado.");
        }

        return members.Select(member => new MemberOutputDTO(
            member.Id,
            member.FirstName,
            member.LastName,
            member.Gender.ToString(),
            member.Email)
        ).ToList();
    }
}