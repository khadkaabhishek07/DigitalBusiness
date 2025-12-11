using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DigitalBusiness.Models;

namespace DigitalBusiness.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Business> Businesses { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<Gallery> Galleries { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Design> Designs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Business entity
        modelBuilder.Entity<Business>()
            .HasKey(b => b.Id);

        modelBuilder.Entity<Business>()
            .HasOne(b => b.Owner)
            .WithMany(u => u.Businesses)
            .HasForeignKey(b => b.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Business>()
            .HasIndex(b => b.Slug)
            .IsUnique();

        // Configure Service entity
        modelBuilder.Entity<Service>()
            .HasKey(s => s.Id);

        modelBuilder.Entity<Service>()
            .HasOne(s => s.Business)
            .WithMany(b => b.Services)
            .HasForeignKey(s => s.BusinessId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure Gallery entity
        modelBuilder.Entity<Gallery>()
            .HasKey(g => g.Id);

        modelBuilder.Entity<Gallery>()
            .HasOne(g => g.Business)
            .WithMany(b => b.Gallery)
            .HasForeignKey(g => g.BusinessId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure Payment entity
        modelBuilder.Entity<Payment>()
            .HasKey(p => p.Id);

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.Business)
            .WithMany(b => b.Payments)
            .HasForeignKey(p => p.BusinessId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure Design entity
        modelBuilder.Entity<Design>()
            .HasKey(d => d.Id);

        // Seed initial designs
        modelBuilder.Entity<Design>().HasData(
            new Design { Id = 1, Name = "Modern", Description = "Clean and minimalist design", PreviewImageUrl = "/designs/modern.jpg" },
            new Design { Id = 2, Name = "Professional", Description = "Corporate and professional style", PreviewImageUrl = "/designs/professional.jpg" },
            new Design { Id = 3, Name = "Creative", Description = "Bold and creative design", PreviewImageUrl = "/designs/creative.jpg" },
            new Design { Id = 4, Name = "Elegant", Description = "Sophisticated and elegant design", PreviewImageUrl = "/designs/elegant.jpg" }
        );
    }
}
