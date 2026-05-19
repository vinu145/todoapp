using Microsoft.EntityFrameworkCore;
using api.Models;   // 👈 ye Student model ka namespace hai

namespace api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
    }
}