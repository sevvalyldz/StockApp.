using Microsoft.EntityFrameworkCore;
using StockApp.Domain.Entities;
using StockApp.Infrastructure.Persistence;

namespace StockApp.Infrastructure.Repositories
{
    public class StockRepository : Repository<Stock>, IStockRepository
    {
        private readonly AppDbContext _ctx;

        public StockRepository(AppDbContext ctx) : base(ctx)
        {
            _ctx = ctx;
        }

        public async Task<List<Stock>> GetActiveWithLookupsAsync()
        {
            return await _ctx.Stocks
                .Where(s => s.IsActive)
                .Include(s => s.StockType!)
                .Include(s => s.StockUnit!)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}