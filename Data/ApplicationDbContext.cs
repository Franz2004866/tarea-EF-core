using Microsoft.EntityFrameworkCore;
using pw2_clase5.Models;

namespace pw2_clase5.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<User>().HasData(
        new User 
        { 
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Username = "user1",
            Email = "user1@gmail.com",
            CreatedAt = DateTime.UtcNow
        },
        new User 
        { 
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Username = "user2",
            Email = "user2@gmail.com",
            CreatedAt = DateTime.UtcNow
        },
        new User 
        { 
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            Username = "user3",
            Email = "user3@gmail.com",
            CreatedAt = DateTime.UtcNow
        },
        new User 
        { 
            Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
            Username = "user4",
            Email = "user4@gmail.com",
            CreatedAt = DateTime.UtcNow
        },
        new User 
        { 
            Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
            Username = "user5",
            Email = "user5@gmail.com",
            CreatedAt = DateTime.UtcNow
        }
    );
}
    }
}
