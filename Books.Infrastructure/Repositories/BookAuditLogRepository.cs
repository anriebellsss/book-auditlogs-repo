using Books.Application.Dtos;
using Books.Application.Enums;
using Books.Application.Repositories;
using Books.Domain.Entities;
using Books.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Books.Infrastructure.Repositories;

internal class BookAuditLogRepository(ApplicationDbContext dbContext)
    : ICommandRepository<BookAuditLog>
    , IBookAuditLogQueryRepository
{
    public async Task AddAsync(BookAuditLog entity, CancellationToken cancellationToken)
    {
        await dbContext.BookAuditLogs.AddAsync(entity);
    }
    public async Task AddRangeAsync(IEnumerable<BookAuditLog> entity, CancellationToken cancellationToken)
    {
        await dbContext.BookAuditLogs.AddRangeAsync(entity);
    }

    public void Delete(BookAuditLog entity)
    {
        dbContext.BookAuditLogs.Remove(entity);
    }
    public void Update(BookAuditLog entity)
    {
        dbContext.BookAuditLogs.Update(entity);
    }

    private IQueryable<BookAuditLog> GetQueryable()
    {
        return dbContext.BookAuditLogs
            .Include(x => x.Book)
            .ThenInclude(b => b.BookAuthors)
            .ThenInclude(ba => ba.Author);
    }

    public async Task<IReadOnlyCollection<BookAuditLog>> GetFilteredAuditLogsAsync(
        List<BookAuditLogColumnDto> filters,
        AuditLogColumnEnum sortBy = AuditLogColumnEnum.ChangedDate,
        bool ascending = true,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = GetQueryable();

        foreach (var filter in filters)
        {
            switch (filter.Column)
            {
                case AuditLogColumnEnum.BookId:
                    query = filter.Operator switch
                    {
                        FilterOperator.Equals => query.Where(x => x.Book != null && x.Book.Id == new Guid(filter.Value)),
                        _ => query
                    };
                    break;

                case AuditLogColumnEnum.BookTitle:
                    query = filter.Operator switch
                    {
                        FilterOperator.Equals => query.Where(x => x.Book != null && x.Book.Title == filter.Value),
                        FilterOperator.Contains => query.Where(x => EF.Functions.Like(x.Book!.Title, $"%{filter.Value}%")),
                        FilterOperator.StartsWith => query.Where(x => EF.Functions.Like(x.Book!.Title, $"{filter.Value}%")),
                        FilterOperator.EndsWith => query.Where(x => EF.Functions.Like(x.Book!.Title, $"%{filter.Value}")),
                        _ => query
                    };
                    break;

                case AuditLogColumnEnum.AuthorName:
                    query = filter.Operator switch
                    {
                        FilterOperator.Equals => query.Where(x => x.Book != null && x.Book.BookAuthors.Any(ba => ba.Author.Name == filter.Value)),
                        FilterOperator.Contains => query.Where(x => x.Book != null && x.Book.BookAuthors.Any(ba => EF.Functions.Like(ba.Author.Name, $"%{filter.Value}%"))),
                        FilterOperator.StartsWith => query.Where(x => x.Book != null && x.Book.BookAuthors.Any(ba => EF.Functions.Like(ba.Author.Name, $"{filter.Value}%"))),
                        FilterOperator.EndsWith => query.Where(x => x.Book != null && x.Book.BookAuthors.Any(ba => EF.Functions.Like(ba.Author.Name, $"%{filter.Value}"))),
                        _ => query
                    };
                    break;

                case AuditLogColumnEnum.PublishedDate:
                    if (DateTime.TryParse(filter.Value, out var publishedDate))
                    {
                        query = filter.Operator switch
                        {
                            FilterOperator.Equals => query.Where(x => x.Book != null && x.Book.PublishedDate == publishedDate),
                            FilterOperator.GreaterThan => query.Where(x => x.Book != null && x.Book.PublishedDate > publishedDate),
                            FilterOperator.LessThan => query.Where(x => x.Book != null && x.Book.PublishedDate < publishedDate),
                            FilterOperator.GreaterThanOrEqual => query.Where(x => x.Book != null && x.Book.PublishedDate >= publishedDate),
                            FilterOperator.LessThanOrEqual => query.Where(x => x.Book != null && x.Book.PublishedDate <= publishedDate),
                            _ => query
                        };
                    }
                    break;

                case AuditLogColumnEnum.ChangedDate:
                    if (DateTime.TryParse(filter.Value, out var changedDate))
                    {
                        query = filter.Operator switch
                        {
                            FilterOperator.Equals => query.Where(x => x.ChangedDate == changedDate),
                            FilterOperator.GreaterThan => query.Where(x => x.ChangedDate > changedDate),
                            FilterOperator.LessThan => query.Where(x => x.ChangedDate < changedDate),
                            FilterOperator.GreaterThanOrEqual => query.Where(x => x.ChangedDate >= changedDate),
                            FilterOperator.LessThanOrEqual => query.Where(x => x.ChangedDate <= changedDate),
                            _ => query
                        };
                    }
                    break;
            }
        }

        // Sorting
        query = (sortBy, ascending) switch
        {
            (AuditLogColumnEnum.BookTitle, true) => query.OrderBy(x => x.Book!.Title),
            (AuditLogColumnEnum.BookTitle, false) => query.OrderByDescending(x => x.Book!.Title),

            (AuditLogColumnEnum.PublishedDate, true) => query.OrderBy(x => x.Book!.PublishedDate),
            (AuditLogColumnEnum.PublishedDate, false) => query.OrderByDescending(x => x.Book!.PublishedDate),

            (AuditLogColumnEnum.AuthorName, true) => query.OrderBy(x => x.Book.BookAuthors.FirstOrDefault().Author.Name),
            (AuditLogColumnEnum.AuthorName, false) => query.OrderByDescending(x => x.Book.BookAuthors.FirstOrDefault().Author.Name),

            (AuditLogColumnEnum.ChangedDate, true) => query.OrderBy(x => x.ChangedDate),
            (AuditLogColumnEnum.ChangedDate, false) => query.OrderByDescending(x => x.ChangedDate),

            _ => query.OrderByDescending(x => x.ChangedDate)
        };

        // Pagination + Projection
        var skip = (page - 1) * pageSize;

        return await query
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }
}
