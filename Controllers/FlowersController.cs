using FlowerStore.Data;
using FlowerStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FlowerStore.Controllers;

public class FlowersController : Controller
{
    private readonly FlowerDbContext _context;
    private const int PageSize = 3;

    public FlowersController(FlowerDbContext context)
    {
        _context = context;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index(string searchString, int? categoryId, int page = 1)
    {
        var query = _context.Flowers.Include(f => f.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            query = query.Where(f => f.Name.ToLower().Contains(searchString.ToLower()));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(f => f.CategoryId == categoryId.Value);
        }

        int totalItems = await query.CountAsync();
        int totalPages = (int)Math.Ceiling(totalItems / (double)PageSize);
        int currentPage = page < 1 ? 1 : (page > totalPages && totalPages > 0 ? totalPages : page);

        var paginatedFlowers = await query
            .OrderBy(f => f.Name)
            .Skip((currentPage - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var viewModel = new FlowersIndexViewModel
        {
            Flowers = paginatedFlowers,
            Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", categoryId),
            SelectedCategoryId = categoryId,
            SearchString = searchString,
            CurrentPage = currentPage,
            TotalPages = totalPages
        };

        return View(viewModel);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetFlowersJson(string searchString, int? categoryId)
    {
        var query = _context.Flowers.Include(f => f.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            query = query.Where(f => f.Name.ToLower().Contains(searchString.ToLower()));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(f => f.CategoryId == categoryId.Value);
        }

        var results = await query
            .OrderBy(f => f.Name)
            .Select(f => new {
                f.Id,
                f.Name,
                f.Price,
                f.Description,
                CategoryName = f.Category != null ? f.Category.Name : "N/A"
            })
            .ToListAsync();

        return Json(results);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var flower = await _context.Flowers
            .Include(f => f.Category)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (flower == null) return NotFound();

        return View(flower);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Buy(int? id)
    {
        if (id == null) return NotFound();
        var flower = await _context.Flowers.FindAsync(id);
        if (flower == null) return NotFound();

        ViewBag.FlowerId = id;
        ViewBag.FlowerName = flower.Name;
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Buy(Purchase purchase)
    {
        if (ModelState.IsValid)
        {
            purchase.Date = DateTime.Now;
            _context.Purchases.Add(purchase);
            await _context.SaveChangesAsync();
            return View("BuySuccess", purchase);
        }
        return View(purchase);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
        return View();
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Price,Description,CategoryId")] Flower flower)
    {
        if (ModelState.IsValid)
        {
            _context.Add(flower);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", flower.CategoryId);
        return View(flower);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var flower = await _context.Flowers.FindAsync(id);
        if (flower == null) return NotFound();
        
        ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", flower.CategoryId);
        return View(flower);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Price,Description,CategoryId")] Flower flower)
    {
        if (id != flower.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(flower);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FlowerExists(flower.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", flower.CategoryId);
        return View(flower);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var flower = await _context.Flowers
            .Include(f => f.Category)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (flower == null) return NotFound();

        return View(flower);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var flower = await _context.Flowers.FindAsync(id);
        if (flower != null)
        {
            _context.Flowers.Remove(flower);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool FlowerExists(int id)
    {
        return _context.Flowers.Any(e => e.Id == id);
    }
}
