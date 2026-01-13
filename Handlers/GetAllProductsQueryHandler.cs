using MediatR;
using CQRSDemo.Data;
using CQRSDemo.Models;
using CQRSDemo.Queries;
using Microsoft.EntityFrameworkCore;

namespace CQRSDemo.Handlers;

// Handler for GetAllProductsQuery
public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, IEnumerable<Product>>
{
    private readonly ApplicationDbContext _context;

    public GetAllProductsQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Products.ToListAsync(cancellationToken);
    }
}