//Data/AppDbContext.cs

using Microsoft.EntityFrameworkCore;
using form_api_next_js.Models;

namespace form_api_next_js.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
    }
}
