using AspNetCoreCqrsPattern.Domain.Entities;

namespace AspNetCoreCqrsPattern.Domain.Abstractions;

public interface IMemberRepo
{
    Task<IEnumerable<Member>> GetAllMembers(CancellationToken cancellationToken = default);

    Task<(IEnumerable<Member> Items, int TotalCount)> GetMembersPaged(int pageNumber, int pageSize,
        CancellationToken cancellationToken = default);

    Task<Member?> GetMemberById(Guid id, CancellationToken cancellationToken = default);
    Task<Member?> GetMemberByEmail(string email, CancellationToken cancellationToken = default);
    void AddMember(Member member);
    void UpdateMember(Member member);
    void DeleteMember(Member member);
}