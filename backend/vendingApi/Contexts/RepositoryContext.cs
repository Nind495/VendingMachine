namespace VendingApi.Contexts
{
    using Microsoft.EntityFrameworkCore;
    using VendingApi.Models;

    public class RepositoryContext : DbContext
    {
        public DbSet<Drink> Drinks { get; set; } = null!;

        public DbSet<ImageModel> Images { get; set; } = null!;
        public DbSet<Coin> Coins { get; set; } = null!;
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=vending;Trusted_Connection=True;");
        }
    }
}
