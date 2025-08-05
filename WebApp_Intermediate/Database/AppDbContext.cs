using Microsoft.EntityFrameworkCore;
using WebApp.Model;

namespace WebApp.Database;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<MediaModel> Media { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MediaModel>(entity =>
        {
            entity.HasKey(e => e.ID);

            entity.OwnsMany(e => e.Details, detail =>
            {
                detail.WithOwner().HasForeignKey("MediaModelID");
                detail.Property<int>("DetailId");
                detail.HasKey("DetailId");
            });
        });
        base.OnModelCreating(modelBuilder);
    }
}