using FinShark.Api.Data;
using FinShark.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FinShark.Api.Repositories
{
    public class CommentRepository : ICommentRepository
    {
        private readonly ApplicationDbContext dbContext;

        public CommentRepository(ApplicationDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public async Task<Comment> AddAsync(Comment comment)
        {
             

            await dbContext.Comments.AddAsync(comment);
            await dbContext.SaveChangesAsync();
            return comment;

        }

        public async Task<Comment?> DeleteAsync(int id)
        {
            var comment = await dbContext.Comments.FindAsync(id);
            if (comment == null)
                return null;

            dbContext.Comments.Remove(comment);
            await dbContext.SaveChangesAsync();

            return comment;
        }

        public async Task<List<Comment>> GetAllAsync()
        {
            return await dbContext.Comments.ToListAsync();
        }

        public async Task<Comment?> GetByIdAsync(int id)
        {
            return await dbContext.Comments.FindAsync(id);
        }

        public async Task<Comment?> UpdateAsync(int id, Comment comment)
        {
            var ExistingComment = await dbContext.Comments.FindAsync(id);
            if (ExistingComment is null)
                return null;

            ExistingComment.Title = comment.Title;
            ExistingComment.Content = comment.Content;
            await dbContext.SaveChangesAsync();

            return ExistingComment;
        }


    }
}
