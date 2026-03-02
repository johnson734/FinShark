using FinShark.Api.DTOs.Comments;
using FinShark.Api.Mapper;
using FinShark.Api.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace FinShark.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class CommentController : ControllerBase
    {
        private readonly ICommentRepository repo;
        private readonly IStockRepository stockRepo;

        public CommentController(ICommentRepository repo, IStockRepository stockRepo)
        {
            this.repo = repo;
            this.stockRepo = stockRepo;
        }


        [HttpGet]
        public async Task<ActionResult<List<CommentDto>>> GetAll()
        {
            var comment = await repo.GetAllAsync();

            comment.Select(c => c.ToCommentDto());

            return Ok(comment);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CommentDto>> GetById(int id)
        {
            var Comment = await repo.GetByIdAsync(id);

            if (Comment is null)
                return BadRequest("No Comments found..");

            return Ok(Comment.ToCommentDto());
        }

        [HttpPost("{stockId:int}")]
        public  async Task<IActionResult> Create([FromRoute] int stockId,[FromBody] CreateCommentDto dto)
        {
            var IsStockExists =await stockRepo.IsStockExists(stockId);

            if (IsStockExists==false)
                return BadRequest("Stock does not exist...");

            var CommentModel = await repo.AddAsync(dto.FromDtoToComment(stockId)); 
            return CreatedAtAction(nameof(GetById), new {id=CommentModel.Id},CommentModel.ToCommentDto());
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<CommentDto>> Update([FromRoute]int id, [FromBody] UpdateCommentDto dto)
        {
            var comment = await repo.UpdateAsync(id, dto.FromUpdateDtoToComment());

            if (comment == null)
                return NotFound();

            return Ok(comment.ToCommentDto());
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var comment = await repo.DeleteAsync(id);

            if (comment is null)
                return NotFound();

            return NoContent();
        }
    }
}
