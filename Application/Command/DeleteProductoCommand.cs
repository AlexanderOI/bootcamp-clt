using MediatR;

namespace Bootcamp.Application.Command
{
    public record DeleteProductoCommand(int Id) : IRequest<bool>;
}
