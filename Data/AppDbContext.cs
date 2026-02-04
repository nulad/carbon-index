using carbon_index.Models;
using Microsoft.EntityFrameworkCore;

namespace carbon_index.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<CarbonIndex> CarbonIndexes { get; set; }
    }
}
