using FinShark.Api.Models;

namespace FinShark.Api.Repositories
{
    public interface ICommentRepository
    {
        Task<List<Comment>> GetAllAsync();
        Task<Comment?> GetByIdAsync(int id);
        Task<Comment> AddAsync(Comment comment);

        Task<Comment?> UpdateAsync(int id,Comment comment);

        Task<Comment?> DeleteAsync(int id);
    }
}
