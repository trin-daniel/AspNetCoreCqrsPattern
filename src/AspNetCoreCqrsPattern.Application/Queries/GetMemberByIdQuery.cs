using AspNetCoreCqrsPattern.Application.DTOs.Output;
using MediatR;

namespace AspNetCoreCqrsPattern.Application.Queries;

public record GetMemberByIdQuery(Guid MemberId): IRequest<MemberOutputDTO>;