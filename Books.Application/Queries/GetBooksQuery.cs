using Books.Application.Common;
using Books.Application.Dtos;
using Books.Application.Repositories;
using Books.Domain.Entities;
using MediatR;

namespace Books.Application.Queries;
public record GetBooksQuery() 
    : IQuery<IReadOnlyCollection<BookDto>>;

public sealed class GetAllBooksQueryHandler(
    IQueryRepository<Book> bookQueryRepository)
    : IRequestHandler<GetBooksQuery, IReadOnlyCollection<BookDto>>
{
    public async Task<IReadOnlyCollection<BookDto>> Handle(
        GetBooksQuery request,
        CancellationToken cancellationToken)
    {
        var books = await bookQueryRepository.GetAllAsync(cancellationToken);

        var result = books
            .Select(b => new BookDto(
                b.Id,
                b.Title,
                b.Description,
                b.PublishedDate,
                b.Authors.Select(a => a.Name).ToList()
            ))
            .ToList();

        return result;
    }
}