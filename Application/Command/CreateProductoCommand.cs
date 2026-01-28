using Bootcamp.Api.Respose;
using MediatR;

namespace Bootcamp.Application.Command
{
    public record CreateProductoCommand(
        string Codigo,
        string Nombre,
        string? Descripcion,
        decimal Precio,
        bool Activo,
        int CategoriaId
    ) : IRequest<ProductoResponse>;
}
