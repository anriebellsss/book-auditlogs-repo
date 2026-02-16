using Books.Application.Common;
using Books.Application.Dtos;
using Books.Application.Repositories;
using Books.Domain.Entities;
using MediatR;

namespace Books.Application.Queries;

public record GetBookQuery(Guid Id) 
    : IQuery<BookDto>;

public sealed class GetBookQueryHandler(
    IQueryRepository<Book> bookRepository)
    : IRequestHandler<GetBookQuery, BookDto?>
{
    public async Task<BookDto?> Handle(
        GetBookQuery request,
        CancellationToken cancellationToken)
    {
        // Get IQueryable for all books including authors
        var book = await bookRepository.GetByIdAsync(request.Id, cancellationToken);
        if (book is null)
        {
            return null;
        }

        return new BookDto(
            book.Id, 
            book.Title, 
            book.Description, 
            book.PublishedDate, 
            book.Authors.Select(a=> a.Name).ToList());
    }
}
