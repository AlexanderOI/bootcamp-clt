using Bootcamp.Api.Respose;
using MediatR;

namespace Bootcamp.Application.Query
{
    public record GetProductoByIdQuery(int Id) : IRequest<ProductoResponse>;
}
