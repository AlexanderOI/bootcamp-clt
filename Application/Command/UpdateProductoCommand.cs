using MediatR;

namespace Bootcamp.Application.Command
{
    public record UpdateProductoCommand(
        int Id,
        string Codigo,
        string Nombre,
        string? Descripcion,
        decimal Precio,
        bool Activo,
        int CategoriaId
    ) : IRequest<bool>;
}
