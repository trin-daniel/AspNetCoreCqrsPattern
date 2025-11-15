using AspNetCoreCqrsPattern.Domain.Entities;
using MediatR;

namespace AspNetCoreCqrsPattern.Application.Commands;

public record DeleteMemberCommand(Guid MemberId) : IRequest<Member>;