namespace VendingApi.Contexts
{
    using Microsoft.EntityFrameworkCore;
    using VendingApi.Models;

    /// <summary>
    /// Репозиторий для mssql.
    /// </summary>
    public class RepositoryContextMSSQL : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RepositoryContextMSSQL"/> class.
        /// </summary>
        /// <param name="configuration">Configuration.</param>
        public RepositoryContextMSSQL(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private readonly IConfiguration _configuration;

        /// <inheritdoc/>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string? connectionString = _configuration.GetConnectionString("MssqlConnection");
            if (connectionString == null)
            {
                return;
            }

            optionsBuilder
                .UseSqlServer(connectionString)
                .EnableSensitiveDataLogging();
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
