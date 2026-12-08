using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Kavezo_Kedd_G5UGGC.Models;

public partial class KavezoDbContext : DbContext
{
    public KavezoDbContext()
    {
    }

    public KavezoDbContext(DbContextOptions<KavezoDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Brew> Brews { get; set; }

    public virtual DbSet<Coffee> Coffees { get; set; }

    public virtual DbSet<Origin> Origins { get; set; }

    public virtual DbSet<Roaster> Roasters { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=KavezoDb;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=60");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Brew>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Brews__3214EC07A3A5DDD6");

            entity.Property(e => e.BrewedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.DoseG).HasColumnType("decimal(5, 1)");
            entity.Property(e => e.Method).HasMaxLength(30);
            entity.Property(e => e.Tds).HasColumnType("decimal(4, 2)");
            entity.Property(e => e.WaterG).HasColumnType("decimal(6, 1)");

            entity.HasOne(d => d.Coffee).WithMany(p => p.Brews)
                .HasForeignKey(d => d.CoffeeId)
                .HasConstraintName("FK_Brews_Coffees");
        });

        modelBuilder.Entity<Coffee>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Coffees__3214EC07AE87DE8E");

            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Process).HasMaxLength(30);
            entity.Property(e => e.RoastLevel).HasMaxLength(20);
            entity.Property(e => e.ScaScore).HasColumnType("decimal(4, 1)");
            entity.Property(e => e.TastingNotes).HasMaxLength(200);

            entity.HasOne(d => d.Origin).WithMany(p => p.Coffees)
                .HasForeignKey(d => d.OriginId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Coffees_Origins");

            entity.HasOne(d => d.Roaster).WithMany(p => p.Coffees)
                .HasForeignKey(d => d.RoasterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Coffees_Roasters");
        });

        modelBuilder.Entity<Origin>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Origins__3214EC07D1E05252");

            entity.Property(e => e.Country).HasMaxLength(60);
            entity.Property(e => e.Latitude).HasColumnType("decimal(8, 5)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(8, 5)");
            entity.Property(e => e.Region).HasMaxLength(80);
        });

        modelBuilder.Entity<Roaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Roasters__3214EC074C6C35F7");

            entity.HasIndex(e => e.Name, "UQ_Roasters_Name").IsUnique();

            entity.Property(e => e.City).HasMaxLength(60);
            entity.Property(e => e.Name).HasMaxLength(80);
            entity.Property(e => e.Website).HasMaxLength(200);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
