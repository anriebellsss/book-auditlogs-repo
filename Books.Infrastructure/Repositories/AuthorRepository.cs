using Books.Application.Repositories;
using Books.Domain.Entities;
using Books.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Books.Infrastructure.Repositories;

internal sealed class AuthorRepository(ApplicationDbContext dbContext)
    : ICommandRepository<Author>
    , IAuthorQueryRepository
{
    public async Task AddAsync(Author author, CancellationToken cancellationToken)
    {
        await dbContext.Authors.AddAsync(author);
    }

    public async Task AddRangeAsync(IEnumerable<Author> entity, CancellationToken cancellationToken)
    {
        await dbContext.Authors.AddRangeAsync(entity);
    }

    public void Delete(Author author)
    {
        dbContext.Authors.Remove(author);
    }

    public void Update(Author author)
    {
        dbContext.Authors.Update(author);
    }

    public async Task<IReadOnlyCollection<Author>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Authors.ToListAsync(cancellationToken);
    }

    public async Task<Author?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.Authors
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<Author?> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        return await dbContext.Authors
            .FirstOrDefaultAsync(b => b.Name == name, cancellationToken);
    }

    public async Task<IReadOnlyCollection<Author>> GetMatchingAuthorsAsync(IReadOnlyCollection<string> names, CancellationToken cancellationToken)
    {
        if (!names.Any())
        {
            return [];
        }

        var matchedAuthors = await dbContext.Authors
            .Where(a => names.Contains(a.Name))
            .ToListAsync(cancellationToken);

        return matchedAuthors;
    }
}
