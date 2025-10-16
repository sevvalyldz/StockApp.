using StockApp.Application.Interfaces;
using StockApp.Domain.Entities;
using StockApp.Infrastructure.Repositories;
using StockApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace StockApp.Application.Services
{
    public class StockService : IStockService
    {
        private readonly IStockRepository _repo;
        private readonly AppDbContext _ctx;

        public StockService(IStockRepository repo, AppDbContext ctx)
        {
            _repo = repo;
            _ctx = ctx;
        }

   
        public Task<List<Stock>> GetAllAsync() => _repo.GetActiveWithLookupsAsync();

       
        public Task<Stock?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

      
        public Task CreateAsync(Stock e) => _repo.AddAsync(e);

       
        public Task UpdateAsync(Stock e) => _repo.UpdateAsync(e);

       
        public Task SoftDeleteAsync(int id) => _repo.SoftDeleteAsync(id);

        
        public async Task<List<StockType>> GetAllTypesAsync()
        {
            return await _ctx.StockTypes
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

      
        public async Task<List<StockUnit>> GetAllUnitsAsync()
        {
            return await _ctx.StockUnits
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToListAsync();
        }
    }
}