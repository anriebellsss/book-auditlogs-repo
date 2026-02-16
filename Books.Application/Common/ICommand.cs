using MediatR;

namespace Books.Application.Common;

public interface ICommand<T> 
    : IRequest<T>
{
}
