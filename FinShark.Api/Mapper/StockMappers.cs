using FinShark.Api.DTOs.Stock;
using FinShark.Api.Models;

namespace FinShark.Api.Mapper
{
    public static class StockMappers
    {
        public static StockDto ToStockDto (this Stock stockModel)
        {
            return new StockDto
            {
                Id = stockModel.Id,
                CompanyName = stockModel.CompanyName,
                Symbol = stockModel.Symbol,
                Purchase = stockModel.Purchase,
                LastDiv = stockModel.LastDiv,
                MarketCap = stockModel.MarketCap,
                Industry = stockModel.Industry,
                //Comments = stockModel.Comments.Select(c => c.ToCommentDto()).ToList()
                Comments = stockModel.Comments.Select(c => c.ToCommentDto()).ToList()

            };
        }

        public static Stock ToStokFromCreateDto(this CreateStockDto dto)
        {
            return new Stock
            { 
                Symbol = dto.Symbol,
                CompanyName = dto.CompanyName,
                Purchase = dto.Purchase,
                LastDiv = dto.LastDiv,
                MarketCap = dto.MarketCap,
                Industry = dto.Industry
            };
        }
    }
}
