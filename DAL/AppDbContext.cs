using Microsoft.EntityFrameworkCore;


namespace Ticket15N.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Models.Member> Members { get; set; }
    }
}
