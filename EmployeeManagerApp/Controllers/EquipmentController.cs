using EmployeeManagerApp.Data;
using EmployeeManagerApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagerApp.Controllers;

public class EquipmentController : Controller
{
    private readonly ApplicationDbContext _context;

    public EquipmentController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Equipment
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var items = await _context.Equipment
            .AsNoTracking()
            .OrderBy(e => e.ItemName)
            .ToListAsync();

        return View(items);
    }

    // GET: Equipment/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Equipment/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("ItemName,Category,Price")] Equipment equipment)
    {
        if (!ModelState.IsValid)
        {
            return View(equipment);
        }

        _context.Equipment.Add(equipment);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: Equipment/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null or <= 0)
        {
            return NotFound();
        }

        var equipment = await _context.Equipment
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);

        return equipment is null ? NotFound() : View(equipment);
    }

    // POST: Equipment/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        [FromRoute] int id,
        [Bind("Id,ItemName,Category,Price")] Equipment equipment)
    {
        if (id <= 0 || id != equipment.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(equipment);
        }

        var existing = await _context.Equipment.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        existing.ItemName = equipment.ItemName;
        existing.Category = equipment.Category;
        existing.Price = equipment.Price;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Equipment.AnyAsync(e => e.Id == id))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Equipment/Delete/5
    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null or <= 0)
        {
            return NotFound();
        }

        var equipment = await _context.Equipment
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);

        return equipment is null ? NotFound() : View(equipment);
    }

    // POST: Equipment/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        [FromRoute] int id,
        [FromForm(Name = "Id")] int formId)
    {
        if (!ModelState.IsValid || id <= 0 || id != formId)
        {
            return NotFound();
        }

        var equipment = await _context.Equipment.FindAsync(id);
        if (equipment is null)
        {
            return NotFound();
        }

        _context.Equipment.Remove(equipment);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Equipment.AsNoTracking().AnyAsync(e => e.Id == id))
            {
                return RedirectToAction(nameof(Index));
            }

            throw;
        }

        return RedirectToAction(nameof(Index));
    }
}