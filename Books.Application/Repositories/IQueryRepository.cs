using Books.Domain.Entities;

namespace Books.Application.Repositories;

public interface IQueryRepository<T>
    where T: BaseEntity
{
    Task<IReadOnlyCollection<T>> GetAllAsync(CancellationToken cancellationToken);

    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<T?> GetByNameAsync(string name, CancellationToken cancellationToken);
}