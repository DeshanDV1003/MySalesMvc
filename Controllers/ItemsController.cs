using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySalesMvc.Web.Data;
using MySalesMvc.Web.Models;

[Authorize]
public class ItemsController : Controller
{
    private readonly ApplicationDbContext _db;
    public ItemsController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index() => View(await _db.Items.AsNoTracking().ToListAsync());

    public IActionResult Create() => View(new Item());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Item model)
    {
        if (!ModelState.IsValid) return View(model);
        _db.Add(model); await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var entity = await _db.Items.FindAsync(id);
        return entity is null ? NotFound() : View(entity);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Item model)
    {
        if (!ModelState.IsValid) return View(model);
        _db.Update(model); await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _db.Items.FindAsync(id);
        return entity is null ? NotFound() : View(entity);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var entity = await _db.Items.FindAsync(id);
        if (entity != null) { _db.Remove(entity); await _db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
