using Microsoft.EntityFrameworkCore;
using SeveranceAdviceBureau.Api.Models;

namespace SeveranceAdviceBureau.Api.Data;

public class BureauDbContext : DbContext
{
    public BureauDbContext(DbContextOptions<BureauDbContext> options) : base(options) { }

    public DbSet<CounselSession> Sessions => Set<CounselSession>();
    public DbSet<AdviserResponse> AdviserResponses => Set<AdviserResponse>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CounselSession>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.Dilemma).IsRequired();
            e.HasMany(s => s.AdviserResponses)
                .WithOne(a => a.Session)
                .HasForeignKey(a => a.SessionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AdviserResponse>(e =>
        {
            e.HasKey(a => a.Id);
            e.Property(a => a.AdviserId).IsRequired().HasMaxLength(20);
            e.Property(a => a.FullText).IsRequired();
        });
    }
}
