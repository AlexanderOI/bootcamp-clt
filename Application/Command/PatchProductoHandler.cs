using Bootcamp.Infraestructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bootcamp.Application.Command
{
    public class PatchProductoHandler : IRequestHandler<PatchProductoCommand, bool>
    {
        private readonly PostgresDbContext _postgresDbContext;
        private readonly ILogger<PatchProductoHandler> _logger;

        public PatchProductoHandler(PostgresDbContext postgresDbContext, ILogger<PatchProductoHandler> logger)
        {
            _postgresDbContext = postgresDbContext;
            _logger = logger;
        }

        public async Task<bool> Handle(PatchProductoCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var producto = await _postgresDbContext.Productos
                    .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

                if (producto == null)
                {
                    _logger.LogWarning("No se encontró producto para actualizar parcialmente con ProductoId={ProductoId}", request.Id);
                    return false;
                }

                if (request.Codigo != null)
                    producto.Codigo = request.Codigo;

                if (request.Nombre != null)
                    producto.Nombre = request.Nombre;

                if (request.Descripcion != null)
                    producto.Descripcion = request.Descripcion;

                if (request.Precio.HasValue)
                    producto.Precio = request.Precio.Value;

                if (request.Activo.HasValue)
                    producto.Activo = request.Activo.Value;

                if (request.CategoriaId.HasValue)
                    producto.CategoriaId = request.CategoriaId.Value;

                producto.FechaActualizacion = DateTime.UtcNow;

                await _postgresDbContext.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Se actualizó parcialmente producto exitosamente con ProductoId={ProductoId}", request.Id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocurrió un error al actualizar parcialmente producto con ProductoId={ProductoId} en la base de datos", request.Id);
                throw;
            }
        }
    }
}
