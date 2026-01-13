using MediatR;

namespace CQRSDemo.Commands;

// Command - প্রোডাক্ট ডিলিট করে (রিটার্ন করে সফল হয়েছে কিনা)
public class DeleteProductCommand : IRequest<bool>
{
    public int Id { get; set; }

    public DeleteProductCommand(int id)
    {
        Id = id;
    }
}
