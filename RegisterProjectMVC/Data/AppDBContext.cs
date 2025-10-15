using auth_test.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace auth_test.Data
{
    public class AppDBContext(DbContextOptions options) : IdentityDbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


        }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        
    }
}
