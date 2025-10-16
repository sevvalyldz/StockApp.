using StockApp.Domain.Entities;

namespace StockApp.Application.Interfaces
{
    public interface IStockService
    {
        Task<List<Stock>> GetAllAsync();
        Task<Stock?> GetByIdAsync(int id);
        Task CreateAsync(Stock stock);
        Task UpdateAsync(Stock stock);
        Task SoftDeleteAsync(int id);
    }
}