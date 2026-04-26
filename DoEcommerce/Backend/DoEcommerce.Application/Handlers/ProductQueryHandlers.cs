using DoEcommerce.Application.DTOs;
using DoEcommerce.Application.Queries;
using DoEcommerce.Domain.Interfaces;
using MediatR;

namespace DoEcommerce.Application.Handlers;

public class ProductQueryHandlers :
    IRequestHandler<GetProductByIdQuery, ProductDto?>,
    IRequestHandler<GetAllProductsQuery, IEnumerable<ProductDto>>,
    IRequestHandler<GetProductsByCategoryQuery, IEnumerable<ProductDto>>,
    IRequestHandler<SearchProductsQuery, IEnumerable<ProductDto>>
{
    private readonly IProductRepository _productRepository;

    public ProductQueryHandlers(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id);
        return product != null ? MapToDto(product) : null;
    }

    public async Task<IEnumerable<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        IEnumerable<Domain.Entities.Product> products;

        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            products = await _productRepository.SearchAsync(request.SearchTerm);
        }
        else if (!string.IsNullOrEmpty(request.Category))
        {
            products = await _productRepository.GetByCategoryAsync(request.Category);
        }
        else
        {
            products = await _productRepository.GetAllAsync();
        }

        return products.Select(MapToDto);
    }

    public async Task<IEnumerable<ProductDto>> Handle(GetProductsByCategoryQuery request, CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetByCategoryAsync(request.Category);
        return products.Select(MapToDto);
    }

    public async Task<IEnumerable<ProductDto>> Handle(SearchProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await _productRepository.SearchAsync(request.SearchTerm);
        return products.Select(MapToDto);
    }

    private static ProductDto MapToDto(Domain.Entities.Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            ImageUrl = product.ImageUrl,
            StockQuantity = product.StockQuantity,
            Category = product.Category,
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}
