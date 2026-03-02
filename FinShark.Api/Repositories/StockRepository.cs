using FinShark.Api.Data;
using FinShark.Api.DTOs.Stock;
using FinShark.Api.Helper;
using FinShark.Api.Mapper;
using FinShark.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FinShark.Api.Repositories
{
    public class StockRepository : IStockRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public StockRepository(ApplicationDbContext _dbContext)
        {
            this._dbContext = _dbContext;
        }

        public async Task<List<Stock>> GetAllAsync(QueryObject query)
        {
            var stocks=    _dbContext.Stocks.Include(c=>c.Comments).AsQueryable();
            //filtering
            if(!string.IsNullOrWhiteSpace(query.CompanyName))
            {
                stocks = stocks.Where(s => s.CompanyName.Contains(query.CompanyName));
            }
            
            if(string.IsNullOrWhiteSpace(query.Symbol))
            {
                stocks=stocks.Where(s=>s.Symbol.Contains(query.Symbol));
            }

            //Sorting
            if(!string.IsNullOrWhiteSpace(query.SortBy))
            {
                if (query.SortBy.Equals("Symbol", StringComparison.OrdinalIgnoreCase))
                {
                    stocks = query.IsDescending ? stocks.OrderByDescending(s => s.Symbol) : stocks.OrderBy(s => s.Symbol);

                }
            }
            //Pagination
            var skipNumber = (query.PagNumber - 1) * query.PageSize;


            return await stocks.Skip(skipNumber).Take(query.PageSize).ToListAsync();

            //return _dbContext.Stocks.Include(c=>c.Comments).ToListAsync();
        }

        public async Task<Stock> AddAsync(Stock stock)
        {
            await _dbContext.Stocks.AddAsync(stock);
            await _dbContext.SaveChangesAsync();
            return stock;
        } 
        public async Task<Stock?> GetByIdAsync(int id)
        {
             return await _dbContext.Stocks.Include(c=>c.Comments).FirstOrDefaultAsync(s=> s.Id==id);
        }

        public async Task<Stock?> UpdateAsync(int id, UpdateStockDto dto)
        {
            var stock = await _dbContext.Stocks.FirstOrDefaultAsync(s => s.Id == id);

            if (stock == null)
                return null;

            stock.Symbol = dto.Symbol;
            stock.CompanyName = dto.CompanyName;
            stock.Purchase = dto.Purchase;
            stock.LastDiv = dto.LastDiv;
            stock.MarketCap = dto.MarketCap;
            stock.Industry = dto.Industry;

            await _dbContext.SaveChangesAsync();
            return stock;
        }

        public async Task<Stock?> DeleteAsync(int id)
        {
             var stock= await _dbContext.Stocks.FirstOrDefaultAsync(s=>s.Id==id);

            if (stock == null)
                return null;

            _dbContext.Stocks.Remove(stock);
            await _dbContext.SaveChangesAsync();

            return stock;
        }

        public async Task<bool> IsStockExists(int id)
        {
             return await _dbContext.Stocks.AnyAsync(s=>s.Id == id);
        }
    }
}
