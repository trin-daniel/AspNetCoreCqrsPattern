using AspNetCoreCqrsPattern.Application.DTOs.Output;
using AspNetCoreCqrsPattern.Application.Exceptions;
using AspNetCoreCqrsPattern.Application.Queries;
using AspNetCoreCqrsPattern.Domain.Abstractions;
using MediatR;

namespace AspNetCoreCqrsPattern.Application.Handlers;

public class GetMemberByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetMemberByIdQuery, MemberOutputDTO>
{
    public async Task<MemberOutputDTO> Handle(GetMemberByIdQuery request, CancellationToken cancellationToken)
    {
        var member = await unitOfWork.MemberRepo.GetMemberById(request.MemberId, cancellationToken);
        if (member is null)
        {
            throw new NotFoundException($"O membro com ID = '{request.MemberId}' não foi encontrado.");
        }

        return new MemberOutputDTO(
            member.Id,
            member.FirstName,
            member.LastName,
            member.Gender.ToString(),
            member.Email
        );
    }
}