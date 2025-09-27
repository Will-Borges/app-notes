using App.Notes.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace App.Notes.Infrastructure.Persistence;
public class AppDbContext : DbContext
{
    public DbSet<Note> Notes => Set<Note>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Note>(e =>
        {
            e.ToTable("notes");
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.Content).HasColumnType("MEDIUMTEXT");
            e.Property(x => x.Favorite).IsRequired();
            e.Property(x => x.UpdatedAt).IsRequired();
        });
    }
}
