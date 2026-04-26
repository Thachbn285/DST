using DoEcommerce.Application.DTOs;
using MediatR;

namespace DoEcommerce.Application.Queries;

public class GetProductByIdQuery : IRequest<ProductDto?>
{
    public int Id { get; set; }
}

public class GetAllProductsQuery : IRequest<IEnumerable<ProductDto>>
{
    public string? Category { get; set; }
    public string? SearchTerm { get; set; }
}

public class GetProductsByCategoryQuery : IRequest<IEnumerable<ProductDto>>
{
    public string Category { get; set; }
}

public class SearchProductsQuery : IRequest<IEnumerable<ProductDto>>
{
    public string SearchTerm { get; set; }
}
