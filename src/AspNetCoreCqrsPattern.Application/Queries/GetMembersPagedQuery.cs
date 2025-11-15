using AspNetCoreCqrsPattern.Application.DTOs.Output;
using MediatR;

namespace AspNetCoreCqrsPattern.Application.Queries;

public class GetMembersPagedQuery : IRequest<PagedResultDTO<MemberOutputDTO>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}