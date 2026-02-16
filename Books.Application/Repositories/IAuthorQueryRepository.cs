using Books.Domain.Entities;

namespace Books.Application.Repositories;

public interface IAuthorQueryRepository 
    : IQueryRepository<Author>
{
    Task<IReadOnlyCollection<Author>> GetMatchingAuthorsAsync(
            IReadOnlyCollection<string> names,
            CancellationToken cancellationToken);
}
