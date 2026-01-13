using MediatR;
using Microsoft.EntityFrameworkCore;
using CQRSDemo.Queries;
using CQRSDemo.Models;
using CQRSDemo.Data;

namespace CQRSDemo.Handlers;

// Handler - GetProductByIdQuery প্রসেস করে
public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, Product?>
{
    private readonly ApplicationDbContext _context;

    public GetProductByIdHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Product?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.Products
            .AsNoTracking() // Read-only তাই tracking দরকার নেই
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);
    }
}
