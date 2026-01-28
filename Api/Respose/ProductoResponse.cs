namespace Bootcamp.Api.Respose
{
    public record ProductoResponse
    (
        int Id,
        string Codigo,
        string Nombre,
        string Descripcion,
        decimal Precio,
        bool Activo,
        int CategoriaId,
        DateTime FechaCreacion,
        DateTime? FechaActualizacion,
        int CantidadStock
    );
}
