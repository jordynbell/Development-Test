using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Domain.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } = default!;
        public DbSet<Group> Groups { get; set; } = default!;
        public DbSet<Permission> Permissions { get; set; } = default!;
        public DbSet<UserGroup> UserGroups { get; set; } = default!;
        public DbSet<GroupPermission> GroupPermissions { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            b.Entity<UserGroup>()
                .HasKey(ug => new { ug.UserId, ug.GroupId });

            b.Entity<GroupPermission>()
                .HasKey(gp => new { gp.GroupId, gp.PermissionId });

            b.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            b.Entity<Permission>().HasData(
                new Permission { Id = 1, Name = "Level 1" },
                new Permission { Id = 2, Name = "Level 2" },
                new Permission { Id = 3, Name = "Level 3" }
            );
        }
    }
}