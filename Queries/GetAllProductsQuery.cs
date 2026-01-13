using MediatR;
using CQRSDemo.Models;

namespace CQRSDemo.Queries;

// Query - শুধুমাত্র ডেটা রিট্রিভ করে, স্টেট পরিবর্তন করে না
public class GetAllProductsQuery : IRequest<IEnumerable<Product>>
{
}