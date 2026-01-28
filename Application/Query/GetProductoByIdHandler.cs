using Bootcamp.Api.Respose;
using Microsoft.EntityFrameworkCore;
using Bootcamp.Infraestructure;
using MediatR;

namespace Bootcamp.Application.Query
{
    public class GetProductoByIdHandler : IRequestHandler<GetProductoByIdQuery, ProductoResponse>
    {
        private readonly PostgresDbContext _postgresDbContext;
        private readonly ILogger<GetProductoByIdHandler> _logger;

        public GetProductoByIdHandler(PostgresDbContext postgresDbContext, ILogger<GetProductoByIdHandler> logger)
        {
            _postgresDbContext = postgresDbContext;
            _logger = logger;
        }

        public async Task<ProductoResponse> Handle(GetProductoByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var producto = await _postgresDbContext.Productos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);
                if (producto == null)
                {
                    _logger.LogWarning("No se encontró producto con ProductoId={ProductoId} en la base de datos", request.Id);
                    return null;
                }
                _logger.LogInformation("Se encontró producto con ProductoId={ProductoId}, Codigo={Codigo}", request.Id, producto.Codigo);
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
                _logger.LogError(ex, "Ocurrió un error al obtener producto con ProductoId={ProductoId} desde la base de datos", request.Id);
                throw;
            }
        }
    }
}
