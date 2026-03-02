using FinShark.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FinShark.Api.Data
{
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {

        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Comment> Comments { get; set; }

        public DbSet<Portfolio> Portfolios { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Portfolio>().HasKey(p => new { p.StockId, p.AppUserId });

            builder.Entity<Portfolio>()
                .HasOne(u => u.AppUser)
                .WithMany(u => u.Portfolios)
                .HasForeignKey(p => p.AppUserId);

            builder.Entity<Portfolio>()
                .HasOne(s => s.Stock)
                .WithMany(p => p.Portfolios)
                .HasForeignKey(p => p.StockId);
             
            List < IdentityRole > roles = new List<IdentityRole> {
                new IdentityRole{ Name = "User" , NormalizedName="USER"},
                new IdentityRole {Name="Admin",NormalizedName="ADMIN"}
            };

            builder.Entity<IdentityRole>().HasData(roles);


        }
    }
}
