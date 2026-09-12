namespace VendingApi.Contexts
{
    using Microsoft.EntityFrameworkCore;
    using VendingApi.Models;

    /// <summary>
    /// Репозиторий для mssql.
    /// </summary>
    public class RepositoryContextMSSQL : DbContext
    {
        private readonly string connectionString = string.Empty;

        /// <summary>
        /// Initializes a new instance of the <see cref="RepositoryContextMSSQL"/> class.
        /// </summary>
        /// <param name="connectionString">Connection string.</param>
        public RepositoryContextMSSQL(DbContextOptions<RepositoryContextMSSQL> options)
            : base(options)
        {
        }

        /// <summary>
        /// Gets or sets таблица напитков.
        /// </summary>
        public DbSet<Drink> Drinks { get; set; } = null!;

        /// <summary>
        /// Gets or sets таблица монет.
        /// </summary>
        public DbSet<Coin> Coins { get; set; } = null!;
    }
}
