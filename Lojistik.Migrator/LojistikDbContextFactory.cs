using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Lojistik.Infrastructure;

namespace Lojistik.Migrator
{
    public class LojistikDbContextFactory : IDesignTimeDbContextFactory<LojistikDbContext>
    {
        public LojistikDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<LojistikDbContext>();
            // Connection string is handled in OnConfiguring of LojistikDbContext if not provided here.
            // But good practice to provide it here to be sure.
            string connectionString = "Server=localhost\\SQLEXPRESS;Database=LojistikDb;Trusted_Connection=True;TrustServerCertificate=True;";
            optionsBuilder.UseSqlServer(connectionString);

            return new LojistikDbContext(optionsBuilder.Options);
        }
    }
}
