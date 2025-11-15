using AspNetCoreCqrsPattern.Domain.Abstractions;
using AspNetCoreCqrsPattern.Domain.Entities;
using AspNetCoreCqrsPattern.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace AspNetCoreCqrsPattern.Infrastructure.Data.Repositories;

public class MemberRepo(AppDbContext context) : IMemberRepo
{
    public async Task<IEnumerable<Member>> GetAllMembers(CancellationToken cancellationToken = default)
    {
        return await context.Members.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<(IEnumerable<Member> Items, int TotalCount)> GetMembersPaged(int pageNumber, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = context.Members.AsNoTracking();
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<Member?> GetMemberById(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Members.FindAsync([id], cancellationToken);
    }

    public async Task<Member?> GetMemberByEmail(string email, CancellationToken cancellationToken = default)
    {
        return await context.Members.FirstOrDefaultAsync(source => source.Email == email, cancellationToken);
    }

    public void AddMember(Member member)
    {
        context.Members.Add(member);
    }

    public void UpdateMember(Member member)
    {
        context.Members.Update(member);
    }

    public void DeleteMember(Member member)
    {
        context.Members.Remove(member);
    }
}