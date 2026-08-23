using Microsoft.EntityFrameworkCore;
using MVCAPPV1.Models;

namespace MVCAPPV1.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
    }
}
