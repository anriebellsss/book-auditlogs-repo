using MediatR;

namespace Books.Application.Common;

public interface IQuery<T>
    : IRequest<T>
{
}
