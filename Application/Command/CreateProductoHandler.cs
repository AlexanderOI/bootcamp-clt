using Bootcamp.Api.Respose;
using Bootcamp.Domain.Entity;
using Bootcamp.Infraestructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bootcamp.Application.Command
{
    public class CreateProductoHandler : IRequestHandler<CreateProductoCommand, ProductoResponse>
    {
        private readonly PostgresDbContext _postgresDbContext;
        private readonly ILogger<CreateProductoHandler> _logger;

        public CreateProductoHandler(PostgresDbContext postgresDbContext, ILogger<CreateProductoHandler> logger)
        {
            _postgresDbContext = postgresDbContext;
            _logger = logger;
        }

        public async Task<ProductoResponse> Handle(CreateProductoCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var producto = new Producto
                {
                    Codigo = request.Codigo,
                    Nombre = request.Nombre,
                    Descripcion = request.Descripcion,
                    Precio = request.Precio,
                    Activo = request.Activo,
                    CategoriaId = request.CategoriaId,
                    FechaCreacion = DateTime.UtcNow,
                    CantidadStock = 0
                };

                _postgresDbContext.Productos.Add(producto);
                await _postgresDbContext.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Se creó producto exitosamente con ProductoId={ProductoId}, Codigo={Codigo}, Nombre={Nombre}", producto.Id, producto.Codigo, producto.Nombre);

                return new ProductoResponse(
                    Id: producto.Id,
                    Codigo: producto.Codigo,
                    Nombre: producto.Nombre,
                    Descripcion: producto.Descripcion,
                    Precio: producto.Precio,
                    Activo: producto.Activo,
                    CategoriaId: producto.CategoriaId,
                    FechaCreacion: producto.FechaCreacion,
                    FechaActualizacion: producto.FechaActualizacion,
                    CantidadStock: producto.CantidadStock
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocurrió un error al crear producto con Codigo={Codigo}, Nombre={Nombre} en la base de datos", request.Codigo, request.Nombre);
                throw;
            }
        }
    }
}
