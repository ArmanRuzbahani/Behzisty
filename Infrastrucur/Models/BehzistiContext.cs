using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Infrastrucur.Models;

public partial class BehzistiContext : DbContext
{
    public BehzistiContext()
    {
    }

    public BehzistiContext(DbContextOptions<BehzistiContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CenterTbl> CenterTbls { get; set; }

    public virtual DbSet<CityTbl> CityTbls { get; set; }

    public virtual DbSet<ProvinceTbl> ProvinceTbls { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=ARMAN\\SQLEXPRESS;Database=behzisti;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CenterTbl>(entity =>
        {
            entity.HasKey(e => e.CenterId);

            entity.ToTable("CenterTbl");

            entity.Property(e => e.CenterId).HasColumnName("CenterID");
        });

        modelBuilder.Entity<CityTbl>(entity =>
        {
            entity.HasKey(e => e.CityId);

            entity.ToTable("CityTbl");

            entity.Property(e => e.CityId).HasColumnName("CityID");
            entity.Property(e => e.CityName).HasMaxLength(250);
            entity.Property(e => e.CountryId).HasColumnName("CountryID");
        });

        modelBuilder.Entity<ProvinceTbl>(entity =>
        {
            entity.HasKey(e => e.ProvinceId).HasName("PK__Province__FD0A6FA3ACE7ACBA");

            entity.ToTable("ProvinceTbl");

            entity.Property(e => e.ProvinceId).HasColumnName("ProvinceID");
            entity.Property(e => e.ProvinceName).HasMaxLength(250);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
