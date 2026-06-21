using Microsoft.EntityFrameworkCore;

namespace assignment_2_
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString =
    "Server=(localdb)\\MSSQLLocalDB;Database=Assignment2Db;Trusted_Connection=True;";

            optionsBuilder.UseSqlServer(connectionString);
        }
    }
}