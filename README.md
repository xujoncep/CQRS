# CQRS Demo - .NET Core MVC

## প্রজেক্ট সম্পর্কে

এটি একটি সম্পূর্ণ CQRS (Command Query Responsibility Segregation) ডেমো প্রজেক্ট যা MediatR লাইব্রেরি ব্যবহার করে তৈরি।

## প্রজেক্ট স্ট্রাকচার

```
CQRSDemo/
├── Commands/                    # Write অপারেশন
│   ├── CreateProductCommand.cs
│   ├── UpdateProductCommand.cs
│   └── DeleteProductCommand.cs
├── Queries/                     # Read অপারেশন
│   ├── GetAllProductsQuery.cs
│   └── GetProductByIdQuery.cs
├── Handlers/                    # Command ও Query হ্যান্ডলার
│   ├── CreateProductHandler.cs
│   ├── UpdateProductHandler.cs
│   ├── DeleteProductHandler.cs
│   ├── GetAllProductsHandler.cs
│   └── GetProductByIdHandler.cs
├── Models/
│   └── Product.cs
├── Data/
│   └── ApplicationDbContext.cs
├── Controllers/
│   └── ProductsController.cs
└── Views/Products/
```

## CQRS কীভাবে কাজ করছে

### Commands (Write অপারেশন)
- `CreateProductCommand` - নতুন প্রোডাক্ট তৈরি
- `UpdateProductCommand` - প্রোডাক্ট আপডেট
- `DeleteProductCommand` - প্রোডাক্ট ডিলিট

### Queries (Read অপারেশন)
- `GetAllProductsQuery` - সব প্রোডাক্ট দেখা
- `GetProductByIdQuery` - নির্দিষ্ট প্রোডাক্ট দেখা

### কন্ট্রোলারে MediatR ব্যবহার

Controller এ সরাসরি DbContext ব্যবহার না করে MediatR এর `Send()` মেথড দিয়ে Command/Query পাঠানো হয়:

```csharp
// Query - ডেটা পড়া
var products = await _mediator.Send(new GetAllProductsQuery());

// Command - ডেটা লেখা
await _mediator.Send(new CreateProductCommand { Name = "নতুন প্রোডাক্ট" });
```

## প্রজেক্ট চালানোর নির্দেশনা

1. প্রজেক্ট ফোল্ডারে যান
2. রিস্টোর করুন: `dotnet restore`
3. রান করুন: `dotnet run`
4. ব্রাউজারে যান: `https://localhost:5001` বা `http://localhost:5000`

## NuGet প্যাকেজ

- MediatR 12.2.0
- Microsoft.EntityFrameworkCore.InMemory 8.0.0

## লেখক

CQRS প্যাটার্ন শেখার জন্য তৈরি ডেমো প্রজেক্ট
