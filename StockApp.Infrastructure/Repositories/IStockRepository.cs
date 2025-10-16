using StockApp.Domain.Entities;

namespace StockApp.Infrastructure.Repositories
{
    public interface IStockRepository : IRepository<Stock>
    {
        Task<List<Stock>> GetActiveWithLookupsAsync();
    }
}