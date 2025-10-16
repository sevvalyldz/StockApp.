using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockApp.Domain.Entities;
using StockApp.Infrastructure.Persistence;

namespace StockApp.Web.Controllers
{
    public class StockUnitsController : Controller
    {
        private readonly AppDbContext _ctx;

        public StockUnitsController(AppDbContext ctx)
        {
            _ctx = ctx;
        }

        
        public async Task<IActionResult> Index(string? search)
        {
            var query = _ctx.StockUnits
                .Include(x => x.StockType)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                query = query.Where(u =>
                    u.Name.ToLower().Contains(search) ||
                    u.Code.ToLower().Contains(search) ||
                    (u.StockType != null && u.StockType.Name.ToLower().Contains(search)));
            }

            var units = await query.OrderBy(x => x.Name).ToListAsync();

            ViewBag.Types = await _ctx.StockTypes
                .Where(x => x.IsActive)
                .ToListAsync();

            ViewBag.Search = search;

            return View(units);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StockUnit stockUnit)
        {
            if (!ModelState.IsValid)
                return RedirectToAction(nameof(Index));

            bool exists = await _ctx.StockUnits.AnyAsync(x => x.Code == stockUnit.Code);
            if (exists)
            {
                TempData["DuplicateMessage"] = "⚠️ Bu birim kodu zaten mevcut!";
                return RedirectToAction(nameof(Index));
            }

            await _ctx.StockUnits.AddAsync(stockUnit);
            await _ctx.SaveChangesAsync();

            TempData["SuccessMessage"] = "✅ Yeni stok birimi başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

      
        [HttpPost]
        public async Task<IActionResult> Edit(StockUnit unit)
        {
            var existing = await _ctx.StockUnits.FindAsync(unit.Id);
            if (existing == null)
                return NotFound();

            existing.Name = unit.Name;
            existing.Code = unit.Code;
            existing.StockTypeId = unit.StockTypeId;
            existing.Type = unit.Type;
            existing.Description = unit.Description;
            existing.PurchasePrice = unit.PurchasePrice;
            existing.PurchaseCurrency = unit.PurchaseCurrency;
            existing.SalePrice = unit.SalePrice;
            existing.SaleCurrency = unit.SaleCurrency;
            existing.PaperRange = unit.PaperRange;

            await _ctx.SaveChangesAsync();

            TempData["SuccessMessage"] = "✅ Stok birimi başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var unit = await _ctx.StockUnits.FindAsync(id);
            if (unit == null)
                return NotFound();

            unit.IsActive = !unit.IsActive;
            await _ctx.SaveChangesAsync();

            string durum = unit.IsActive ? "aktif hale getirildi" : "pasif hale getirildi";
            TempData["SuccessMessage"] = $"🔁 Stok birimi {durum}.";

            return RedirectToAction(nameof(Index));
        }

        
        public async Task<IActionResult> Delete(int id)
        {
            var unit = await _ctx.StockUnits.FindAsync(id);
            if (unit == null)
                return NotFound();

            _ctx.StockUnits.Remove(unit);
            await _ctx.SaveChangesAsync();

            TempData["SuccessMessage"] = "🗑️ Stok birimi kalıcı olarak silindi.";
            return RedirectToAction(nameof(Index));
        }

        
        [HttpGet]
        public async Task<IActionResult> GetUnit(int id)
        {
            var unit = await _ctx.StockUnits
                .Include(x => x.StockType)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (unit == null)
                return NotFound();

            return Json(new
            {
                id = unit.Id,
                name = unit.Name,
                code = unit.Code,
                stockTypeId = unit.StockTypeId,
                type = unit.Type,
                description = unit.Description,
                purchasePrice = unit.PurchasePrice,
                purchaseCurrency = unit.PurchaseCurrency,
                salePrice = unit.SalePrice,
                saleCurrency = unit.SaleCurrency,
                paperRange = unit.PaperRange
            });
        }
    }
}