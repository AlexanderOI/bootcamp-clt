using Bootcamp.Api.Request;
using Bootcamp.Api.Respose;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Bootcamp.Application.Query;
using Bootcamp.Application.Command;
using Serilog;

namespace Bootcamp.Api
{
    [ApiController]
    [Route("v1/api/productos")] // Ruta base sugerida por tus HttpGet
    public class ProductoController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<ProductoController> _logger;
        public ProductoController(IMediator mediator, ILogger<ProductoController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        /// <summary> Obtiene la lista de todos los productos. </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ProductoResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ProductoResponse>>> GetProducto()
        {
            try
            {
                _logger.LogInformation("Se inició petición para obtener la lista de todos los productos");
                var productos = await _mediator.Send(new GetProductoQuery());
                var productosList = productos.ToList();
                
                if (productosList.Count == 0)
                {
                    _logger.LogInformation("No se encontraron productos en la base de datos");
                    return NoContent();
                }
                
                _logger.LogInformation("Se obtuvieron {Count} productos exitosamente", productosList.Count);
                return Ok(productosList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocurrió un error al obtener la lista de productos");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary> Obtiene el detalle de un producto por su identificador. </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ProductoResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ProductoResponse>> GetProductoById([FromRoute] int id)
        {
            try
            {
                _logger.LogInformation("Se inició petición para obtener producto con ProductoId={ProductoId}", id);
                var producto = await _mediator.Send(new GetProductoByIdQuery(id));
                if (producto == null)
                {
                    _logger.LogWarning("No se encontró producto con ProductoId={ProductoId}", id);
                    return NotFound();
                }
                _logger.LogInformation("Se obtuvo producto exitosamente con ProductoId={ProductoId}", id);
                return Ok(producto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocurrió un error al obtener producto con ProductoId={ProductoId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary> Crea un nuevo producto. </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ProductoResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProductoResponse>> CreateProducto([FromBody] CreateProductoRequest request)
        {
            try
            {
                _logger.LogInformation("Se inició petición para crear producto con Codigo={Codigo}, Nombre={Nombre}", request.Codigo, request.Nombre);
                var command = new CreateProductoCommand(
                    Codigo: request.Codigo,
                    Nombre: request.Nombre,
                    Descripcion: request.Descripcion,
                    Precio: request.Precio,
                    Activo: request.Activo,
                    CategoriaId: request.CategoriaId
                );

                var producto = await _mediator.Send(command);
                _logger.LogInformation("Se creó producto exitosamente con ProductoId={ProductoId}, Codigo={Codigo}", producto.Id, producto.Codigo);
                return CreatedAtAction(nameof(GetProductoById), new { id = producto.Id }, producto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocurrió un error al crear producto con Codigo={Codigo}, Nombre={Nombre}", request.Codigo, request.Nombre);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary> Actualiza un producto existente (Total). </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateProducto(int id, [FromBody] UpdateProductoRequest request)
        {
            try
            {
                _logger.LogInformation("Se inició petición para actualizar producto con ProductoId={ProductoId}", id);
                var command = new UpdateProductoCommand(
                    Id: id,
                    Codigo: request.Codigo,
                    Nombre: request.Nombre,
                    Descripcion: request.Descripcion,
                    Precio: request.Precio,
                    Activo: request.Activo,
                    CategoriaId: request.CategoriaId
                );

                var resultado = await _mediator.Send(command);
                
                if (!resultado)
                {
                    _logger.LogWarning("No se encontró producto para actualizar con ProductoId={ProductoId}", id);
                    return NotFound();
                }

                _logger.LogInformation("Se actualizó producto exitosamente con ProductoId={ProductoId}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocurrió un error al actualizar producto con ProductoId={ProductoId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary> Actualiza parcialmente un producto. </summary>
        [HttpPatch("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PatchProducto(int id, [FromBody] PatchProductoRequest request)
        {
            try
            {
                _logger.LogInformation("Se inició petición para actualizar parcialmente producto con ProductoId={ProductoId}", id);
                var command = new PatchProductoCommand(
                    Id: id,
                    Codigo: request.Codigo,
                    Nombre: request.Nombre,
                    Descripcion: request.Descripcion,
                    Precio: request.Precio,
                    Activo: request.Activo,
                    CategoriaId: request.CategoriaId
                );

                var resultado = await _mediator.Send(command);
                
                if (!resultado)
                {
                    _logger.LogWarning("No se encontró producto para actualizar parcialmente con ProductoId={ProductoId}", id);
                    return NotFound();
                }

                _logger.LogInformation("Se actualizó parcialmente producto exitosamente con ProductoId={ProductoId}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocurrió un error al actualizar parcialmente producto con ProductoId={ProductoId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary> Elimina un producto. </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            try
            {
                _logger.LogInformation("Se inició petición para eliminar producto con ProductoId={ProductoId}", id);
                var command = new DeleteProductoCommand(id);
                var resultado = await _mediator.Send(command);
                
                if (!resultado)
                {
                    _logger.LogWarning("No se encontró producto para eliminar con ProductoId={ProductoId}", id);
                    return NotFound();
                }

                _logger.LogInformation("Se eliminó producto exitosamente con ProductoId={ProductoId}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocurrió un error al eliminar producto con ProductoId={ProductoId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}