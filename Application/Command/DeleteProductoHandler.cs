using Bootcamp.Infraestructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Bootcamp.Application.Command
{
    public class DeleteProductoHandler : IRequestHandler<DeleteProductoCommand, bool>
    {
        private readonly PostgresDbContext _postgresDbContext;
        private readonly ILogger<DeleteProductoHandler> _logger;

        public DeleteProductoHandler(PostgresDbContext postgresDbContext, ILogger<DeleteProductoHandler> logger)
        {
            _postgresDbContext = postgresDbContext;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteProductoCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var producto = await _postgresDbContext.Productos
                    .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

                if (producto == null)
                {
                    _logger.LogWarning("No se encontró producto para eliminar con ProductoId={ProductoId}", request.Id);
                    return false;
                }

                _postgresDbContext.Productos.Remove(producto);
                await _postgresDbContext.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Se eliminó producto exitosamente con ProductoId={ProductoId}, Codigo={Codigo}", request.Id, producto.Codigo);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocurrió un error al eliminar producto con ProductoId={ProductoId} en la base de datos", request.Id);
                throw;
            }
        }
    }
}
