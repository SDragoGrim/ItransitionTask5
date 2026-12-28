using ItransitionTask5.Server.Classes;
using Microsoft.EntityFrameworkCore;

namespace ItransitionTask5.Server.Contexts
{
    public class UserDbContext(DbContextOptions<UserDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(b =>
            {
                b.Property(u => u.Name).HasMaxLength(20);
                b.Property(u => u.Surname).HasMaxLength(20);
                b.Property(u => u.MiddleName).HasMaxLength(20);
                b.HasIndex(u => u.Email).IsUnique();
                b.HasIndex(u => u.ConfirmToken).IsUnique();
            });
        }
    }
}
