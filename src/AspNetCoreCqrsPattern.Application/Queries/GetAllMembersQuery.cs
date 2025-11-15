using AspNetCoreCqrsPattern.Application.DTOs.Output;
using MediatR;

namespace AspNetCoreCqrsPattern.Application.Queries;

public record GetAllMembersQuery : IRequest<IEnumerable<MemberOutputDTO>>;