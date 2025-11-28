using Microsoft.EntityFrameworkCore;
using ProjectManagerAPI.Model;

namespace ProjectManagerAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Project> Projects { get; set; }
    }
}
