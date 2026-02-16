using Books.Application.Common;
using Books.Application.Enums;
using Books.Application.Repositories;
using Books.Domain.Entities;
using MediatR;

namespace Books.Application.Commands;

public record UpdateBookCommand(
    Guid Id,
    string Title,
    string Description,
    DateTime PublishedDate,
    IReadOnlyCollection<string> AuthorNames)
    : ICommand<(Guid BookId, CommandResponseEnum ResponseEnum)>;

public sealed class UpdateBookCommandHandler(
    IQueryRepository<Book> bookQueryRepository,
    ICommandRepository<Author> authorCommandRepository,
    IAuthorQueryRepository authorQueryRepository)
    : IRequestHandler<UpdateBookCommand, (Guid BookId, CommandResponseEnum ResponseEnum)>
{
    public async Task<(Guid BookId, CommandResponseEnum ResponseEnum)> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
    {
        var existingBook = await bookQueryRepository.GetByIdAsync(request.Id, cancellationToken);
        if (existingBook is null)
        {
            return (Guid.Empty, CommandResponseEnum.NotFound);
        }

        var existingBookByName = await bookQueryRepository.GetByNameAsync(request.Title, cancellationToken);
        if (existingBookByName is not null 
            && existingBookByName.Id != request.Id)
        {
            return (Guid.Empty, CommandResponseEnum.Duplicate);
        }

        existingBook.Update(
            request.Title,
            request.Description,
            request.PublishedDate);

        var matchedAuthors = await authorQueryRepository.GetMatchingAuthorsAsync(request.AuthorNames, cancellationToken);
        var matchedNames = matchedAuthors.Select(a => a.Name).ToHashSet();

        var newNames = request.AuthorNames.Where(n => !matchedNames.Contains(n)).ToList();
        var newAuthors = newNames.Select(name => new Author(name)).ToList();

        foreach (var author in newAuthors)
        {
            await authorCommandRepository.AddAsync(author, cancellationToken);
        }

        var deletedAuthors = existingBook.Authors
            .Where(a => !request.AuthorNames.Contains(a.Name))
            .ToList();

        foreach (var author in deletedAuthors)
        {
            existingBook.RemoveAuthor(author.Id);
        }

        var authorsToAssign = matchedAuthors.Concat(newAuthors);
        foreach (var author in authorsToAssign)
        {
            if (!existingBook.Authors.Any(a => a.Id == author.Id))
            {
                existingBook.AddAuthor(author);
            }
        }

        return (existingBook.Id, CommandResponseEnum.Success);
    }
}