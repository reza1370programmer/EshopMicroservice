using IDP.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace IDP.Infra.Data
{
    public class ShopCommandDbContext : DbContext
    {
        public ShopCommandDbContext(DbContextOptions<ShopCommandDbContext> options)
           : base(options)
        {
        }
        public DbSet<User> Tbl_Users { get; set; }
        //public DbSet<Outbox> Tbl_Outbox { get; set; }
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
        }

    }
}