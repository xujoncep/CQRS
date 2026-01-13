using MediatR;
using CQRSDemo.Models;

namespace CQRSDemo.Commands;

// Command - প্রোডাক্ট আপডেট করে
public class UpdateProductCommand : IRequest<Product?>
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
}
