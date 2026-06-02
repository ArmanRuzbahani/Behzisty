using System;
using System.Collections.Generic;
using Identity.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.DbContext;

public partial class IdentityDbContext : Microsoft.EntityFrameworkCore.DbContext
{
    public IdentityDbContext(DbContextOptions<IdentityDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<LegalDonorTbl> LegalDonorTbls { get; set; }

    public virtual DbSet<OrganizationUnitTbl> OrganizationUnitTbls { get; set; }

    public virtual DbSet<RealDonorTbl> RealDonorTbls { get; set; }

    public virtual DbSet<RefreshTokenTbl> RefreshTokenTbls { get; set; }

    public virtual DbSet<UserRoleTbl> UserRoleTbls { get; set; }

    public virtual DbSet<UserTbl> UserTbls { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LegalDonorTbl>(entity =>
        {
            entity.HasOne(d => d.User).WithOne(p => p.LegalDonorTbl).HasConstraintName("FK_LegalDonorTbl_UserTbl");
        });

        modelBuilder.Entity<OrganizationUnitTbl>(entity =>
        {
            entity.HasKey(e => e.OrganizationID).HasName("PK_OrganizationTbl");
        });

        modelBuilder.Entity<RefreshTokenTbl>(entity =>
        {
            entity.HasKey(e => e.TokenID).HasName("PK_RefreshTbl");
        });

        modelBuilder.Entity<UserTbl>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__UserTbl__3214EC07F0BA1FB1");

            entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Organization).WithMany(p => p.UserTbls)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_UserTbl_OrganizationUnitTbl");

            entity.HasOne(d => d.UserRole).WithMany(p => p.UserTbls).HasConstraintName("FK_UserTbl_UserRoleTbl");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
