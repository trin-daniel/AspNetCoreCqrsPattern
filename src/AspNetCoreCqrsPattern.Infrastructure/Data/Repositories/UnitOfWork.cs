using AspNetCoreCqrsPattern.Domain.Abstractions;
using AspNetCoreCqrsPattern.Infrastructure.Data.Context;

namespace AspNetCoreCqrsPattern.Infrastructure.Data.Repositories;

public class UnitOfWork(AppDbContext context) : IUnitOfWork, IDisposable
{
    public IMemberRepo MemberRepo { get; } = new MemberRepo(context);

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        context.Dispose();
        GC.SuppressFinalize(this);
    }
}