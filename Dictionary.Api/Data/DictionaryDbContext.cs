using Dictionary.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Dictionary.Api.Data;

public class DictionaryDbContext : DbContext
{
    public DictionaryDbContext(DbContextOptions<DictionaryDbContext> options) : base(options)
    {
    }

    public DbSet<Word> Words => Set<Word>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Word>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.WordText).IsUnique();
            entity.Property(e => e.WordText).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Meaning).IsRequired();
            entity.Property(e => e.Phonetic).HasMaxLength(100);
        });
    }
}
