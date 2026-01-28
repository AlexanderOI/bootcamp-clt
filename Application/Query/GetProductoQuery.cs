using Bootcamp.Api.Respose;
using MediatR;

namespace Bootcamp.Application.Query
{
    public record GetProductoQuery() : IRequest<IEnumerable<ProductoResponse>>;
}
