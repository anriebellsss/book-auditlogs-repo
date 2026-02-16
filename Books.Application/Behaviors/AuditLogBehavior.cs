using Books.Application.Common;
using Books.Application.Repositories;
using Books.Domain.Entities;
using MediatR;

namespace Books.Application.Behaviors;

public sealed class AuditLoggingBehavior<TRequest, TResponse>(
    IQueryAuditRepository<Book> bookQueryAuditRepository, 
    IQueryAuditRepository<BookAuthor> bookAuthorQueryAuditRepository,
    ICommandRepository<BookAuditLog> auditRepository,
    IUnitOfWork unitOfWork)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : ICommand<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // Execute the command handler first
        var response = await next();

        var auditLogs = new List<BookAuditLog>();

        var changedBooks = await bookQueryAuditRepository.GetChangedEntities(cancellationToken);

        foreach (var (book, originalValues) in changedBooks)
        {
            if (book is null)
            {
                continue;
            }

            string description;

            if (bookQueryAuditRepository.IsAdded(book))
            {
                description = $"Book '{book.Title}' with id {book.Id} was created.";
                auditLogs.Add(new BookAuditLog(book.Id, description));
                continue;
            }

            if (bookQueryAuditRepository.IsDeleted(book))
            {
                description = $"Book '{book.Title}' with id {book.Id} was deleted.";
                auditLogs.Add(new BookAuditLog(book.Id, description));
                continue;
            }

            if (bookQueryAuditRepository.IsModified(book))
            {

                if (originalValues == null || originalValues.Count == 0)
                {
                    continue;
                }

                if (originalValues.TryGetValue(nameof(Book.Title), out var oldTitle) &&
                    oldTitle?.ToString() != book.Title)
                {
                    auditLogs.Add(new BookAuditLog(book.Id, $"Title changed from '{oldTitle}' to '{book.Title}'"));
                }

                if (originalValues.TryGetValue(nameof(Book.PublishedDate), out var oldDate) &&
                    !Equals(oldDate, book.PublishedDate))
                {
                    auditLogs.Add(new BookAuditLog(book.Id, $"PublishedDate changed from '{oldDate}' to '{book.PublishedDate}'"));
                }
            }
        }

        var changedBookAuthors = await bookAuthorQueryAuditRepository.GetChangedEntities(cancellationToken);

        foreach (var (bookAuthors, originalValues) in changedBookAuthors)
        {
            if (bookAuthors is null)
            {
                continue;
            }

            string description;

            if (bookAuthorQueryAuditRepository.IsAdded(bookAuthors))
            {
                description = $"Author '{bookAuthors.Author.Name}' is assigned.";
                auditLogs.Add(new BookAuditLog(bookAuthors.BookId, description));
            }

            if (bookAuthorQueryAuditRepository.IsDeleted(bookAuthors))
            {
                description = $"Author '{bookAuthors.Author.Name}' is removed.";
                auditLogs.Add(new BookAuditLog(bookAuthors.BookId, description));
            }
        }


        if (auditLogs.Any())
        {
            await auditRepository.AddRangeAsync(auditLogs, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return response;
    }
}
