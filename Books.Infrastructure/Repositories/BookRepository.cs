using Books.Application.Repositories;
using Books.Domain.Entities;
using Books.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Books.Infrastructure.Repositories;

internal sealed class BookRepository(ApplicationDbContext dbContext)
    : ICommandRepository<Book>
    , IQueryRepository<Book>
    , IQueryAuditRepository<Book>
{
    public async Task AddAsync(Book book, CancellationToken cancellationToken)
    {
        await dbContext.Books.AddAsync(book);
    }
    public async Task AddRangeAsync(IEnumerable<Book> entity, CancellationToken cancellationToken)
    {
        await dbContext.Books.AddRangeAsync(entity);
    }

    public void Delete(Book book)
    {
        dbContext.Books.Remove(book);
    }

    public void Update(Book book)
    {
        dbContext.Books.Update(book);
    }

    public async Task<IReadOnlyCollection<Book>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Books
            .Include(b => b.BookAuthors)
            .ThenInclude(ba => ba.Author)
            .ToListAsync(cancellationToken);
    }

    public async Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.Books
            .Include(b => b.BookAuthors)
            .ThenInclude(ba => ba.Author)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<Book?> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        return await dbContext.Books
            .Include(b => b.BookAuthors)
            .ThenInclude(ba => ba.Author)
            .FirstOrDefaultAsync(b => b.Title == name, cancellationToken);
    }

    public Task<IReadOnlyCollection<(Book Entity, IDictionary<string, object> OriginalValues)>> GetChangedEntities(CancellationToken cancellationToken)
    {

        var result = new List<(Book, IDictionary<string, object>)>();

        var bookEntries = dbContext.ChangeTracker
            .Entries<Book>()
            .Where(e =>
                e.State == EntityState.Added ||
                e.State == EntityState.Modified ||
                e.State == EntityState.Deleted);

        foreach (var entry in bookEntries)
        {
            var originalValues = entry.OriginalValues.Properties
                .ToDictionary(p => p.Name, p => entry.OriginalValues[p]);

            result.Add((entry.Entity, originalValues));
        }

        return Task.FromResult<IReadOnlyCollection<(Book, IDictionary<string, object>)>>(
            result.AsReadOnly());
    }

    public bool IsAdded(Book entity)
    {
        var entry = dbContext.Entry(entity);
        return entry.State == EntityState.Added;
    }

    public bool IsModified(Book entity)
    {
        var entry = dbContext.Entry(entity);
        return entry.State == EntityState.Modified;
    }

    public bool IsDeleted(Book entity)
    {
        var entry = dbContext.Entry(entity);
        return entry.State == EntityState.Deleted;
    }
}
