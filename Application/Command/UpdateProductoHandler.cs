using Bootcamp.Infraestructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bootcamp.Application.Command
{
    public class UpdateProductoHandler : IRequestHandler<UpdateProductoCommand, bool>
    {
        private readonly PostgresDbContext _postgresDbContext;
        private readonly ILogger<UpdateProductoHandler> _logger;

        public UpdateProductoHandler(PostgresDbContext postgresDbContext, ILogger<UpdateProductoHandler> logger)
        {
            _postgresDbContext = postgresDbContext;
            _logger = logger;
        }

        public async Task<bool> Handle(UpdateProductoCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var producto = await _postgresDbContext.Productos
                    .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

                if (producto == null)
                {
                    _logger.LogWarning("No se encontró producto para actualizar con ProductoId={ProductoId}", request.Id);
                    return false;
                }

                producto.Codigo = request.Codigo;
                producto.Nombre = request.Nombre;
                producto.Descripcion = request.Descripcion;
                producto.Precio = request.Precio;
                producto.Activo = request.Activo;
                producto.CategoriaId = request.CategoriaId;
                producto.FechaActualizacion = DateTime.UtcNow;

                await _postgresDbContext.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Se actualizó producto exitosamente con ProductoId={ProductoId}, Codigo={Codigo}", request.Id, request.Codigo);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocurrió un error al actualizar producto con ProductoId={ProductoId} en la base de datos", request.Id);
                throw;
            }
        }
    }
}
