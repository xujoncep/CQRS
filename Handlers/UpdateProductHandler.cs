using MediatR;
using CQRSDemo.Commands;
using CQRSDemo.Models;
using CQRSDemo.Data;

namespace CQRSDemo.Handlers;

// Handler - UpdateProductCommand প্রসেস করে
public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, Product?>
{
    private readonly ApplicationDbContext _context;

    public UpdateProductHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Product?> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products.FindAsync(new object[] { request.Id }, cancellationToken);

        if (product == null)
            return null;

        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.Stock = request.Stock;
        product.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return product;
    }
}
