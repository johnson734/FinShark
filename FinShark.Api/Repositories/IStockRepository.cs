using FinShark.Api.DTOs.Stock;
using FinShark.Api.Helper;
using FinShark.Api.Models;

namespace FinShark.Api.Repositories
{
    public interface IStockRepository
    {
        Task<List<Stock>> GetAllAsync(QueryObject query);
        Task<Stock?> GetByIdAsync(int id);
        Task<Stock> AddAsync(Stock stockmodel);

        Task<Stock?> UpdateAsync(int id,UpdateStockDto dto);

        Task<Stock?> DeleteAsync(int id);   
         
        Task<bool> IsStockExists(int id);
    }
}
