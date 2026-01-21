using Feane.Context;
using Feane.ViewModels.Product;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Feane.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _context.Products.Select(p => new ProductGetVM()
        {
            Id =  p.Id,
            Title =  p.Title,
            Description =  p.Description,
            Price =  p.Price,
            Image =   p.Image,
            CategoryName =  p.Category.Name
        }).ToListAsync();
        return View(products);
    }
}