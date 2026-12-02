using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Entities;
namespace TaskFlow.Infrastructure.Persistence;
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<AppUser> Users => Set<AppUser>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<TaskItem>(e => { e.HasKey(x => x.Id); e.Property(x => x.Title).HasMaxLength(120).IsRequired(); e.Property(x => x.Description).HasMaxLength(2000); e.Property(x => x.Status).HasConversion<string>(); e.HasIndex(x => x.UserId); e.HasOne<AppUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade); });
        model.Entity<AppUser>(e => { e.HasKey(x => x.Id); e.Property(x => x.Email).HasMaxLength(254).IsRequired(); e.HasIndex(x => x.Email).IsUnique(); e.Property(x => x.DisplayName).HasMaxLength(80); e.Property(x => x.PasswordHash).IsRequired(); });
    }
}
