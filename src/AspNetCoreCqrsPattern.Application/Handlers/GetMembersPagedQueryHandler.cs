using AspNetCoreCqrsPattern.Application.DTOs.Output;
using AspNetCoreCqrsPattern.Application.Queries;
using AspNetCoreCqrsPattern.Domain.Abstractions;
using MediatR;

namespace AspNetCoreCqrsPattern.Application.Handlers;

public class GetMembersPagedQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetMembersPagedQuery, PagedResultDTO<MemberOutputDTO>>
{
    public async Task<PagedResultDTO<MemberOutputDTO>> Handle(GetMembersPagedQuery request,
        CancellationToken cancellationToken)
    {
        if (request.PageNumber < 1) request.PageNumber = 1;
        if (request.PageSize < 1) request.PageSize = 10;
        if (request.PageSize > 100) request.PageSize = 100;

        var (members, totalCount) =
            await unitOfWork.MemberRepo.GetMembersPaged(request.PageNumber, request.PageSize, cancellationToken);

        var items = members.Select(member =>
                new MemberOutputDTO(member.Id, member.FirstName, member.LastName, member.Gender.ToString(),
                    member.Email))
            .ToList();

        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

        return new PagedResultDTO<MemberOutputDTO>
        {
            Items = items,
            Pagination = new PaginationMetadata
            {
                CurrentPage = request.PageNumber,
                PageSize = request.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasPreviousPage = request.PageNumber > 1,
                HasNextPage = request.PageNumber < totalPages
            }
        };
    }
}