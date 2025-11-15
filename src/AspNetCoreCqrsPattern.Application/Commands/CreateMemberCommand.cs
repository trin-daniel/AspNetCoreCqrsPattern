using AspNetCoreCqrsPattern.Application.DTOs.Output;
using MediatR;

namespace AspNetCoreCqrsPattern.Application.Commands;

public record CreateMemberCommand(string FirstName, string LastName, string Gender, string Email)
    : IRequest<MemberOutputDTO>;