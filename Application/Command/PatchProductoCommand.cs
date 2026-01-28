using MediatR;

namespace Bootcamp.Application.Command
{
    public record PatchProductoCommand(
        int Id,
        string? Codigo,
        string? Nombre,
        string? Descripcion,
        decimal? Precio,
        bool? Activo,
        int? CategoriaId
    ) : IRequest<bool>;
}
