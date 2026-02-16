using Books.Application.Common;
using Books.Infrastructure.Persistence;

namespace Books.Infrastructure.Common;

public class UnitOfWork(ApplicationDbContext dbContext) 
    : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.SaveChangesAsync(cancellationToken);
    }
}
