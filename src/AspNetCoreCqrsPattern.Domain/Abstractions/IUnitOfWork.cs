namespace AspNetCoreCqrsPattern.Domain.Abstractions;

public interface IUnitOfWork
{
    IMemberRepo MemberRepo { get; }
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}