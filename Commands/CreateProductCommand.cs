using MediatR;
using CQRSDemo.Models;

namespace CQRSDemo.Commands;

// Command - সিস্টেমের স্টেট পরিবর্তন করে (নতুন প্রোডাক্ট তৈরি)
public class CreateProductCommand : IRequest<Product>
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
}
