using Books.Application.Common;
using Books.Application.Repositories;
using Books.Domain.Entities;
using MediatR;

namespace Books.Application.Commands;

public record DeleteBookCommand(Guid Id)
    : ICommand<bool>;

public sealed class DeleteBookCommandHandler(
    ICommandRepository<Book> commandRepository,
    IQueryRepository<Book> queryRepository)
    : IRequestHandler<DeleteBookCommand, bool>
{
    public async Task<bool> Handle(DeleteBookCommand request, CancellationToken cancellationToken)
    {
        var existingBook = await queryRepository.GetByIdAsync(request.Id, cancellationToken);

        if (existingBook is null)
        {
            return false;
        }

        commandRepository.Delete(existingBook);
        return true;
    }
}
