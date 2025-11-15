using AspNetCoreCqrsPattern.Application.DTOs.Output;
using MediatR;

namespace AspNetCoreCqrsPattern.Application.Commands;

public record UpdateMemberCommand(
    Guid MemberId,
    string FirstName,
    string LastName,
    string Gender,
    string Email) : IRequest<MemberOutputDTO>;