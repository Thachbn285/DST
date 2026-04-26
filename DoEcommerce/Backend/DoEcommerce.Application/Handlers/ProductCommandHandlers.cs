using DoEcommerce.Application.Commands;
using DoEcommerce.Domain.Entities;
using DoEcommerce.Domain.Interfaces;
using DoEcommerce.Domain.Events;
using MediatR;

namespace DoEcommerce.Application.Handlers;

public class ProductCommandHandlers :
    IRequestHandler<CreateProductCommand, int>,
    IRequestHandler<UpdateProductCommand>,
    IRequestHandler<DeleteProductCommand>,
    IRequestHandler<UpdateProductStockCommand>
{
    private readonly IProductRepository _productRepository;
    private readonly IRabbitMqPublisher _rabbitMqPublisher;
    private readonly IKafkaProducer _kafkaProducer;

    public ProductCommandHandlers(IProductRepository productRepository, IRabbitMqPublisher rabbitMqPublisher, IKafkaProducer kafkaProducer)
    {
        _productRepository = productRepository;
        _rabbitMqPublisher = rabbitMqPublisher;
        _kafkaProducer = kafkaProducer;
    }

    public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product(
            request.Name,
            request.Description,
            request.Price,
            request.ImageUrl,
            request.StockQuantity,
            request.Category);

        var createdProduct = await _productRepository.AddAsync(product);

        // Publish events
        var productCreatedEvent = new ProductCreatedEvent(
            createdProduct.Id,
            createdProduct.Name,
            createdProduct.Price,
            createdProduct.Category,
            createdProduct.StockQuantity);

        await _rabbitMqPublisher.PublishProductEventAsync(productCreatedEvent);
        await _kafkaProducer.PublishProductEventAsync(productCreatedEvent);

        return createdProduct.Id;
    }

    public async Task Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id);
        if (product == null)
            throw new KeyNotFoundException($"Product with ID {request.Id} not found");

        product.UpdateDetails(
            request.Name,
            request.Description,
            request.Price,
            request.ImageUrl,
            request.Category);

        await _productRepository.UpdateAsync(product);
    }

    public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        await _productRepository.DeleteAsync(request.Id);
    }

    public async Task Handle(UpdateProductStockCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id);
        if (product == null)
            throw new KeyNotFoundException($"Product with ID {request.Id} not found");

        var oldStockQuantity = product.StockQuantity;
        product.UpdateStock(request.NewStockQuantity);
        await _productRepository.UpdateAsync(product);

        // Publish stock update event
        var stockUpdatedEvent = new ProductStockUpdatedEvent(
            product.Id,
            product.Name,
            oldStockQuantity,
            request.NewStockQuantity);

        await _rabbitMqPublisher.PublishProductEventAsync(stockUpdatedEvent);
        await _kafkaProducer.PublishProductEventAsync(stockUpdatedEvent);
    }
}
