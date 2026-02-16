using Books.Domain.Entities;

namespace Books.Application.Repositories;

public interface IQueryAuditRepository<T>
    where T : BaseEntity
{
    Task<IReadOnlyCollection<(T Entity, IDictionary<string, object> OriginalValues)>> GetChangedEntities(CancellationToken cancellationToken);

    bool IsAdded(T entity);

    bool IsModified(T entity);

    bool IsDeleted(T entity);
}
