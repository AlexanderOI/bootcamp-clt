using Bootcamp.Api.Respose;
using Microsoft.EntityFrameworkCore;
using Bootcamp.Infraestructure;
using MediatR;

namespace Bootcamp.Application.Query
{
    public class GetProductoHandler : IRequestHandler<GetProductoQuery, IEnumerable<ProductoResponse>>
    {
        private readonly PostgresDbContext _postgresDbContext;
        private readonly ILogger<GetProductoHandler> _logger;

        public GetProductoHandler(PostgresDbContext postgresDbContext, ILogger<GetProductoHandler> logger)
        {
            _postgresDbContext = postgresDbContext;
            _logger = logger;
        }

        public async Task<IEnumerable<ProductoResponse>> Handle(GetProductoQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var productos = await _postgresDbContext.Productos
                    .AsNoTracking()
                    .Select(p => new ProductoResponse(
                        p.Id,
                        p.Codigo,
                        p.Nombre,
                        p.Descripcion,
                        p.Precio,
                        p.Activo,
                        p.CategoriaId,
                        p.FechaCreacion,
                        p.FechaActualizacion,
                        p.CantidadStock
                    ))
                    .ToListAsync(cancellationToken);

                _logger.LogInformation("Se obtuvieron {Count} productos de la base de datos", productos.Count);
                return productos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocurrió un error al obtener la lista de productos desde la base de datos");
                throw;
            }
        }
    }
}
