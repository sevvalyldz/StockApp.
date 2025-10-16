using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockApp.Domain.Entities;
using StockApp.Infrastructure.Persistence;

namespace StockApp.Web.Controllers
{
    public class StockTypesController : Controller
    {
        private readonly AppDbContext _ctx;

        public StockTypesController(AppDbContext ctx)
        {
            _ctx = ctx;
        }

        
        public async Task<IActionResult> Index(string? search)
        {
            var query = _ctx.StockTypes.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                query = query.Where(t => t.Name.ToLower().Contains(search));
            }

            var types = await query.OrderBy(x => x.Name).ToListAsync();
            ViewBag.Search = search;

            return View(types);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(StockType type)
        {
            if (!ModelState.IsValid)
                return View(type);

            bool exists = await _ctx.StockTypes.AnyAsync(x => x.Name == type.Name);
            if (exists)
            {
                TempData["DuplicateMessage"] = "⚠️ Bu stok türü zaten mevcut!";
                return RedirectToAction(nameof(Index));
            }

            _ctx.StockTypes.Add(type);
            await _ctx.SaveChangesAsync();

            TempData["SuccessMessage"] = "✅ Yeni stok türü başarıyla eklendi!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetType(int id)
        {
            var type = await _ctx.StockTypes.FindAsync(id);
            if (type == null)
                return NotFound();

            return Json(new
            {
                id = type.Id,
                name = type.Name
            });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(StockType type)
        {
            if (!ModelState.IsValid)
                return RedirectToAction(nameof(Index));

            var existing = await _ctx.StockTypes.FindAsync(type.Id);
            if (existing == null)
                return NotFound();

            existing.Name = type.Name;
            await _ctx.SaveChangesAsync();

            TempData["SuccessMessage"] = "✏️ Stok türü başarıyla güncellendi!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var type = await _ctx.StockTypes.FindAsync(id);
            if (type == null)
                return NotFound();

            type.IsActive = !type.IsActive;
            await _ctx.SaveChangesAsync();

            TempData["SuccessMessage"] = type.IsActive
                ? "✅ Stok türü yeniden aktif hale getirildi."
                : "🗃️ Stok türü pasif hale getirildi.";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var type = await _ctx.StockTypes.FindAsync(id);
            if (type != null)
            {
                type.IsActive = false;
                await _ctx.SaveChangesAsync();
            }

            TempData["DeleteMessage"] = "🗑️ Stok türü pasif hale getirildi.";
            return RedirectToAction(nameof(Index));
        }
    }
}