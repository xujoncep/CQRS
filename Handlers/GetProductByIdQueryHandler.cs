using MediatR;
using CQRSDemo.Data;
using CQRSDemo.Models;
using CQRSDemo.Queries;
using Microsoft.EntityFrameworkCore;

namespace CQRSDemo.Handlers;

// Handler for GetProductByIdQuery
public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, Product?>
{
    private readonly ApplicationDbContext _context;

    public GetProductByIdQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Product?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.Products.FindAsync(new object[] { request.Id }, cancellationToken);
    }
}