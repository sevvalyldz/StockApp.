using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StockApp.Application.Interfaces;
using StockApp.Domain.Entities;
using StockApp.Infrastructure.Persistence;

namespace StockApp.Web.Controllers
{
    public class StocksController : Controller
    {
        private readonly IStockService _stockService;
        private readonly AppDbContext _ctx;
        private readonly ILogger<StocksController> _logger;

        public StocksController(IStockService stockService, AppDbContext ctx, ILogger<StocksController> logger)
        {
            _stockService = stockService;
            _ctx = ctx;
            _logger = logger;
        }

      
        public async Task<IActionResult> Index(string? search)
        {
            _logger.LogInformation("📦 Stok listesi yükleniyor...");

            var query = _ctx.Stocks
                .Include(s => s.StockType)
                .Include(s => s.StockUnit)
                .Where(s => s.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();
                _logger.LogInformation("🔎 Arama filtresi: {Search}", search);

                query = query.Where(s =>
                    s.Name.ToLower().Contains(search) ||
                    s.Code.ToLower().Contains(search) ||
                    (s.StockType != null && s.StockType.Name.ToLower().Contains(search)) ||
                    (s.StockUnit != null && s.StockUnit.Name.ToLower().Contains(search)));
            }

            var stocks = await query.ToListAsync();
            _logger.LogInformation("📦 {Count} adet stok yüklendi.", stocks.Count);

           
            await LoadDropdownDataAsync();

            ViewBag.Search = search;
            return View(stocks);
        }

        
        public async Task<IActionResult> Edit(int id)
        {
            _logger.LogInformation("✏️ Stok düzenleme isteği alındı. ID={Id}", id);

            var stock = await _stockService.GetByIdAsync(id);
            if (stock == null)
            {
                _logger.LogWarning("⚠️ Stok bulunamadı. ID={Id}", id);
                return NotFound();
            }

            
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Stock stock)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("⚠️ Geçersiz model ile düzenleme denemesi yapıldı: {@Stock}", stock);
                await LoadDropdownDataAsync();
                return RedirectToAction(nameof(Index));
            }

            await _stockService.UpdateAsync(stock);
            _logger.LogInformation("✅ Stok güncellendi. ID={Id}, Name={Name}", stock.Id, stock.Name);

            TempData["SuccessMessage"] = "✏️ Stok başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation("📄 Stok detayları isteniyor. ID={Id}", id);

            var stock = await _stockService.GetByIdAsync(id);
            if (stock == null)
            {
                _logger.LogWarning("⚠️ Stok bulunamadı. ID={Id}", id);
                return NotFound();
            }

            return Json(new
            {
                id = stock.Id,
                name = stock.Name,
                code = stock.Code,
                price = stock.Price,
                stockTypeId = stock.StockTypeId,
                stockUnitId = stock.StockUnitId
            });
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            _logger.LogInformation("🆕 Yeni stok ekleme sayfası açıldı.");
            await LoadDropdownDataAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Stock stock)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(" | ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));

                _logger.LogWarning("⚠️ Geçersiz model: {Errors}", errors);
                return BadRequest(new { success = false, message = errors });
            }

            try
            {
                await _stockService.CreateAsync(stock);

                
                if (string.IsNullOrWhiteSpace(stock.Code))
                {
                    stock.Code = $"STK-{stock.Id:D4}";
                    _ctx.Stocks.Update(stock);
                    await _ctx.SaveChangesAsync();
                }

                _logger.LogInformation("✅ Yeni stok eklendi: {Name}, Kod={Code}", stock.Name, stock.Code);

              
                return Ok(new
                {
                    success = true,
                    message = $"Stok başarıyla eklendi ({stock.Code})"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Stok eklenirken hata oluştu: {Message}", ex.Message);
                return BadRequest(new
                {
                    success = false,
                    message = "Stok eklenirken bir hata oluştu: " + ex.Message
                });
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogWarning("🗑️ Stok pasif hale getiriliyor. ID={Id}", id);

            await _stockService.SoftDeleteAsync(id);
            TempData["DeleteMessage"] = "🗑️ Stok başarıyla pasif hale getirildi.";

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropdownDataAsync()
        {
            var types = await _ctx.StockTypes
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToListAsync();

            var units = await _ctx.StockUnits
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToListAsync();

            ViewBag.StockTypes = new SelectList(types ?? new List<StockType>(), "Id", "Name");
            ViewBag.StockUnits = new SelectList(units ?? new List<StockUnit>(), "Id", "Name");

            _logger.LogInformation("📊 Dropdown verileri yüklendi: {TypeCount} tür, {UnitCount} birim.",
                types?.Count ?? 0, units?.Count ?? 0);
        }
    }
}