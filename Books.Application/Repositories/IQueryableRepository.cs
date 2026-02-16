using Books.Domain.Entities;

namespace Books.Application.Repositories;

public interface IQueryableRepository<T>
    where T : BaseEntity
{
    Task<IQueryable<T>> GetQueryableAsync(CancellationToken cancellationToken);
}
