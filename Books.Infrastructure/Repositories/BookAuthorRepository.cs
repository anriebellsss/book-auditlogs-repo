using Books.Application.Repositories;
using Books.Domain.Entities;
using Books.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Books.Infrastructure.Repositories;

internal sealed class BookAuthorRepository(ApplicationDbContext dbContext)
    : IQueryAuditRepository<BookAuthor>
{

    public Task<IReadOnlyCollection<(BookAuthor Entity, IDictionary<string, object> OriginalValues)>> GetChangedEntities(CancellationToken cancellationToken)
    {
        var result = new List<(BookAuthor, IDictionary<string, object>)>();

        var bookAuthorEntries = dbContext.ChangeTracker
            .Entries<BookAuthor>()
            .Where(e =>
                e.State == EntityState.Added ||
                e.State == EntityState.Deleted);

        foreach (var entry in bookAuthorEntries)
        {
            var originalValues = entry.OriginalValues.Properties
                .ToDictionary(p => p.Name, p => entry.OriginalValues[p]);

            result.Add((entry.Entity, originalValues));
        }

        return Task.FromResult<IReadOnlyCollection<(BookAuthor, IDictionary<string, object>)>>(
            result.AsReadOnly());
    }

    public bool IsAdded(BookAuthor entity)
    {
        var entry = dbContext.Entry(entity);
        return entry.State == EntityState.Added;
    }

    public bool IsModified(BookAuthor entity)
    {
        var entry = dbContext.Entry(entity);
        return entry.State == EntityState.Modified;
    }

    public bool IsDeleted(BookAuthor entity)
    {
        var entry = dbContext.Entry(entity);
        return entry.State == EntityState.Deleted;
    }
}
