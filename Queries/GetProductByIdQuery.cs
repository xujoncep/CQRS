using MediatR;
using CQRSDemo.Models;

namespace CQRSDemo.Queries;

// Query - একটি নির্দিষ্ট প্রোডাক্ট আইডি দিয়ে খুঁজে বার করে
public class GetProductByIdQuery : IRequest<Product?>
{
    public int Id { get; }

    public GetProductByIdQuery(int id)
    {
        Id = id;
    }
}