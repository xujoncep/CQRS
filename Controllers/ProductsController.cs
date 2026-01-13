using Microsoft.AspNetCore.Mvc;
using MediatR;
using CQRSDemo.Commands;
using CQRSDemo.Queries;
using CQRSDemo.Models;

namespace CQRSDemo.Controllers;

public class ProductsController : Controller
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // GET: Products - Query ব্যবহার করে সব প্রোডাক্ট দেখায়
    public async Task<IActionResult> Index()
    {
        var products = await _mediator.Send(new GetAllProductsQuery());
        return View(products);
    }

    // GET: Products/Details/5 - Query ব্যবহার করে একটি প্রোডাক্ট দেখায়
    public async Task<IActionResult> Details(int id)
    {
        var product = await _mediator.Send(new GetProductByIdQuery(id));
        
        if (product == null)
            return NotFound();

        return View(product);
    }

    // GET: Products/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Products/Create - Command ব্যবহার করে প্রোডাক্ট তৈরি করে
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProductCommand command)
    {
        if (ModelState.IsValid)
        {
            await _mediator.Send(command);
            return RedirectToAction(nameof(Index));
        }
        return View(command);
    }

    // GET: Products/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _mediator.Send(new GetProductByIdQuery(id));
        
        if (product == null)
            return NotFound();

        var command = new UpdateProductCommand
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock
        };

        return View(command);
    }

    // POST: Products/Edit/5 - Command ব্যবহার করে প্রোডাক্ট আপডেট করে
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateProductCommand command)
    {
        if (id != command.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            var result = await _mediator.Send(command);
            
            if (result == null)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }
        return View(command);
    }

    // GET: Products/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _mediator.Send(new GetProductByIdQuery(id));
        
        if (product == null)
            return NotFound();

        return View(product);
    }

    // POST: Products/Delete/5 - Command ব্যবহার করে প্রোডাক্ট ডিলিট করে
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _mediator.Send(new DeleteProductCommand(id));
        return RedirectToAction(nameof(Index));
    }
}
