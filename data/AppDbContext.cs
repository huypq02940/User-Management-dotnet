using Microsoft.EntityFrameworkCore;
using UserManagement.model;

namespace UserManagement.data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> users => Set<User>();
    public DbSet<Role> roles => Set<Role>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Role>(e =>
        {
            e.ToTable("roles");
            e.HasKey(x => x.id);

            e.Property(x => x.id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            e.Property(x => x.name)
                .HasColumnName("name")
                .HasMaxLength(50)
                .IsRequired();

            e.HasIndex(x => x.name).IsUnique();
        });

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasKey(x => x.id);

            e.Property(x => x.id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            e.Property(x => x.username)
                .HasColumnName("username")
                .HasMaxLength(100)
                .IsRequired();

            e.Property(x => x.password)
                .HasColumnName("password")
                .HasMaxLength(255)
                .IsRequired();

            e.Property(x => x.active)
                .HasColumnName("active");

            e.Property(x => x.roleId)
                .HasColumnName("role_id")
                .IsRequired();

            e.HasIndex(x => x.username).IsUnique();

            e.HasOne(x => x.role)
                .WithMany(r => r.users)
                .HasForeignKey(x => x.roleId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
