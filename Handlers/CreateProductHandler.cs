using MediatR;
using CQRSDemo.Commands;
using CQRSDemo.Models;
using CQRSDemo.Data;

namespace CQRSDemo.Handlers;

// Handler - CreateProductCommand প্রসেস করে
public class CreateProductHandler : IRequestHandler<CreateProductCommand, Product>
{
    private readonly ApplicationDbContext _context;

    public CreateProductHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Product> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Stock = request.Stock,
            CreatedAt = DateTime.UtcNow
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        return product;
    }
}
