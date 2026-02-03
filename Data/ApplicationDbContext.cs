using Microsoft.EntityFrameworkCore;

namespace furkantural_crypt.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<Models.Log> Logs { get; set; }
    }
}
