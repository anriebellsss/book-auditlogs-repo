using Books.Domain.Entities;

namespace Books.Application.Repositories;

public interface ICommandRepository<T>
    where T: BaseEntity
{
    Task AddAsync(T entity, CancellationToken cancellationToken);

    Task AddRangeAsync(IEnumerable<T> entity, CancellationToken cancellationToken);

    void Delete(T entity);

    void Update(T entity);
}