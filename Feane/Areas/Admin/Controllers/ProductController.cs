using Feane.Context;
using Feane.Helper;
using Feane.Models;
using Feane.ViewModels.Product;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Feane.Areas.Admin.Controllers;
[Area("Admin")]
public class ProductController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly string _folderPath;

    public ProductController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
        _folderPath = Path.Combine(_env.WebRootPath, "images");
    }

    public async Task<IActionResult> Index()
    {
        await _sendCategoriesWithViewBag();
        var product = await _context.Products.Select(c => new ProductGetVM()
        {
            Id =  c.Id,
            Image = c.Image,
            CategoryName = c.Category.Name,
            Description = c.Description,
            Price = c.Price,
            Title =  c.Title
        }).ToListAsync();
        return View(product);
    }

    public async Task<IActionResult> Create()
    {
        await _sendCategoriesWithViewBag();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProductCreateVM vm)
    {
        await _sendCategoriesWithViewBag();
        if (!ModelState.IsValid)
            return View(vm);
        var existCategory = await _context.Categories.AnyAsync(c=>c.Id==vm.CategoryId);
        if (!existCategory)
        {
            ModelState.AddModelError("CategoryId", "Category does not exist");
            return View(vm);
        }

        if (!vm.Image?.CheckType("image") ?? false)
        {
            ModelState.AddModelError("Image", "Zehmet olmasa image tipli sekil yukleyin");
            return View(vm);
        }

        if (!vm.Image?.CheckSize(2) ?? false)
        {
            ModelState.AddModelError("Image","Sekilin max olcusu 2mb ola biler.");
            return View(vm);
        }

        string uniqueFileName = await vm.Image.FileUploadAsync(_folderPath);

        Product product = new()
        {
            Title =  vm.Title,
            Description = vm.Description,
            Price = vm.Price,
            CategoryId = vm.CategoryId,
            Image = uniqueFileName
        };
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));

    }

    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if(product is null)
            return NotFound();
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(int id)
    {
        await _sendCategoriesWithViewBag();
        var product = await _context.Products.FindAsync(id);
        if(product is null)
            return NotFound();
        ProductUpdateVM vm = new()
        {
            Title =  product.Title,
            Description = product.Description,
            Price = product.Price
        };
        
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Update(ProductUpdateVM vm)
    {
        await _sendCategoriesWithViewBag();
        if (!ModelState.IsValid)
            return View(vm);
        var existCategory = await _context.Categories.AnyAsync(c=>c.Id==vm.CategoryId);
        if (!existCategory)
        {
            ModelState.AddModelError("CategoryId", "Category does not exist");
            return View(vm);
        }
        if (!vm.Image?.CheckType("image") ?? false)
        {
            ModelState.AddModelError("Image", "Zehmet olmasa image tipli sekil yukleyin");
            return View(vm);
        }

        if (!vm.Image?.CheckSize(2) ?? false)
        {
            ModelState.AddModelError("Image","Sekilin max olcusu 2mb ola biler.");
            return View(vm);
        }
        
        var existProduct = await _context.Products.FindAsync(vm.Id);
        if (existProduct is null)
            return NotFound();
        existProduct.Title = vm.Title;
        existProduct.Description = vm.Description;
        existProduct.Price = vm.Price;
        existProduct.CategoryId = vm.CategoryId;
        if (vm.Image is not null)
        {
            string newImagePath = await vm.Image.FileUploadAsync(_folderPath);
            string oldImagePath = Path.Combine(_folderPath,existProduct.Image);
            ExtensionMethod.DeleteFile(oldImagePath);
            existProduct.Image = newImagePath;
        }
        
        _context.Products.Update(existProduct);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task _sendCategoriesWithViewBag()
    {
        var category = await _context.Categories.Select(c => new SelectListItem()
        {
            Value =  c.Id.ToString(),
            Text = c.Name
        }).ToListAsync();
        ViewBag.Categories = category;
    }
}