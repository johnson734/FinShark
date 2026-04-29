using FinShark.Api.Data;
using FinShark.Api.DTOs.Stock;
using FinShark.Api.Helper;
using FinShark.Api.Mapper;
using FinShark.Api.Repositories;
using FinShark.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace FinShark.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StockController : ControllerBase
    {
        private readonly IStockRepository repo;

        public StockController(IStockRepository repo)
        {
            this.repo = repo;
        }

        [ValidateSymboFilter]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryObject query)
        {
            var stocks = await repo.GetAllAsync(query);

            stocks.Select(s => s.ToStockDto());

            if (stocks is null)
                return NotFound();

            return Ok(stocks);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var stock = await repo.GetByIdAsync(id);

            if (stock is null)
                return NotFound();

            return Ok(stock.ToStockDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateStockDto dto)
        {
            var StockModel = dto.ToStokFromCreateDto();
            await repo.AddAsync(StockModel);
            return CreatedAtAction(nameof(GetById), new { id = StockModel.Id }, StockModel.ToStockDto());
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateStockDto dto)
        {
            var stock = await repo.UpdateAsync(id, dto);

            if (stock is null)
                return NotFound();

            return NoContent();
        }


        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var stock = await repo.DeleteAsync(id); 

            if (stock is null)
                return NotFound();  

            return NoContent();
        }

    }
}
