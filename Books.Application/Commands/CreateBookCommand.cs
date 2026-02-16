using Books.Application.Common;
using Books.Application.Enums;
using Books.Application.Repositories;
using Books.Domain.Entities;
using MediatR;

namespace Books.Application.Commands;

public record CreateBookCommand(
    string Title,
    string Description,
    DateTime PublishedDate,
    IReadOnlyCollection<string> AuthorNames)
    : ICommand<(Guid BookId, CommandResponseEnum ResponseEnum)>;

public sealed class CreateBookCommandHandler(
    ICommandRepository<Book> bookCommandRepository,
    IQueryRepository<Book> bookQueryRepository,
    ICommandRepository<Author> authorCommandRepository,
    IAuthorQueryRepository authorQueryRepository)
    : IRequestHandler<CreateBookCommand, (Guid BookId, CommandResponseEnum ResponseEnum)>
{
    public async Task<(Guid BookId, CommandResponseEnum ResponseEnum)> Handle(CreateBookCommand request, CancellationToken cancellationToken)
    {
        var isBookExisting = await bookQueryRepository.GetByNameAsync(request.Title, cancellationToken);
        if (isBookExisting is not null)
        {
            return (Guid.Empty, CommandResponseEnum.Duplicate);
        }

        var matchedAuthors = await authorQueryRepository.GetMatchingAuthorsAsync(request.AuthorNames, cancellationToken);
        var existingNames = matchedAuthors.Select(a => a.Name).ToHashSet();
        var newNames = request.AuthorNames.Where(n => !existingNames.Contains(n)).ToList();
        var newAuthors = newNames.Select(name => new Author(name)).ToList();

        var authorsToAssign = matchedAuthors.Union(newAuthors);
        var authors = new List<Author>();

        foreach (var author in newAuthors)
        {
            await authorCommandRepository.AddAsync(author, cancellationToken);
        }

        foreach (var author in authorsToAssign)
        {
            authors.Add(author);
        }

        var book = new Book(
            request.Title,
            request.Description,
            request.PublishedDate,
            authors
        );

        await bookCommandRepository.AddAsync(book, cancellationToken);

        return (book.Id, CommandResponseEnum.Success);
    }
}