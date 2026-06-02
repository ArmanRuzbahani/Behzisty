using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Entities;

public partial class AppDbContext : DbContext
{
	public AppDbContext(DbContextOptions<AppDbContext> options)
		: base(options)
	{
	}

	public DbSet<CityTbl> CityTbls { get; set; }
	public DbSet<DegreeTbl> DegreeTbls { get; set; }
	public DbSet<ProvinceTbl> ProvinceTbls { get; set; }
	public DbSet<VolunteerJobTbl> VolunteerJobTbls { get; set; }
	public DbSet<RealDonorProfileTbl> RealDonorProfileTbls { get; set; }
	public DbSet<LegalDonorProfileTbl> LegalDonorProfileTbls { get; set; }
	public DbSet<DonorBaseTbl> DonorBaseTbls { get; set; }
	public DbSet<UserTbl> UserTbls { get; set; }
	public virtual DbSet<LegalDonorTbl> LegalDonorTbls { get; set; }
	public virtual DbSet<RealDonorTbl> RealDonorTbls { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<CityTbl>(entity =>
		{
			entity.HasKey(e => e.CityId);
			entity.ToTable("CityTbl");
			entity.Property(e => e.CityId).HasColumnName("CityID");
			entity.Property(e => e.CityName).HasMaxLength(250);
			entity.Property(e => e.CountryId).HasColumnName("CountryID");
		});

		modelBuilder.Entity<DegreeTbl>(entity =>
		{
			entity.HasKey(e => e.DegreeId);
			entity.ToTable("DegreeTbl");
			entity.Property(e => e.DegreeId).HasColumnName("DegreeID");
			entity.Property(e => e.Name).HasMaxLength(100);
		});

		modelBuilder.Entity<ProvinceTbl>(entity =>
		{
			entity.HasKey(e => e.ProvinceId).HasName("PK__Province__FD0A6FA36C061B34");
			entity.ToTable("ProvinceTbl");
			entity.Property(e => e.ProvinceId).HasColumnName("ProvinceID");
			entity.Property(e => e.ProvinceName).HasMaxLength(250);
		});

		modelBuilder.Entity<VolunteerJobTbl>(entity =>
		{
			entity.HasKey(e => e.VolunteerJobId);
			entity.ToTable("VolunteerJobTbl");
			entity.Property(e => e.VolunteerJobId).HasColumnName("VolunteerJobID");
			entity.Property(e => e.Name).HasMaxLength(100);
		});

		modelBuilder.Entity<DonorBaseTbl>(entity =>
		{
			entity.HasKey(e => e.DonorId);
			entity.ToTable("DonorBaseTbl");
			entity.Property(e => e.DonorId).HasColumnName("DonorID");
			entity.Property(e => e.DonorType).HasColumnName("DonorType");
			entity.Property(e => e.ProfileStatus).HasColumnName("ProfileStatus");
			entity.Property(e => e.CreatedAt).HasColumnName("CreatedAt");
			entity.Property(e => e.UpdatedAt).HasColumnName("UpdatedAt");
			entity.Property(e => e.CompletedAt).HasColumnName("CompletedAt");
		});

		modelBuilder.Entity<RealDonorProfileTbl>(entity =>
		{
			entity.HasKey(e => e.RdonorId);
			entity.ToTable("RealDonorProfileTbl");
			entity.Property(e => e.RdonorId).HasColumnName("RdonorID");
			entity.Property(e => e.DonorId).HasColumnName("DonorID");
			entity.Property(e => e.UserID).HasColumnName("UserID");
			entity.Property(e => e.FirstName).HasColumnName("FirstName");
			entity.Property(e => e.LastName).HasColumnName("LastName");
			entity.Property(e => e.NationalCode).HasColumnName("NationalCode");
			entity.Property(e => e.BirthDate).HasColumnName("BirthDate");
			entity.Property(e => e.Gender).HasColumnName("Gender");
			entity.Property(e => e.Email).HasColumnName("Email");
			entity.Property(e => e.ProvinceId).HasColumnName("ProvinceID");
			entity.Property(e => e.CityId).HasColumnName("CityID");
			entity.Property(e => e.PostalCode).HasColumnName("PostalCode");
			entity.Property(e => e.Address).HasColumnName("Address");
			entity.Property(e => e.AddressDetails).HasColumnName("AddressDetails");
			entity.Property(e => e.DegreeId).HasColumnName("DegreeID");
			entity.Property(e => e.VolunteerJobId).HasColumnName("VolunteerJobID");
			entity.Property(e => e.CreatedAt).HasColumnName("CreatedAt");
			entity.Property(e => e.UpdatedAt).HasColumnName("UpdatedAt");
			entity.Property(e => e.Skills).HasColumnName("Skills");

			entity.HasOne(d => d.Donor)
				.WithMany(p => p.RealDonorProfileTbls)
				.HasForeignKey(d => d.DonorId)
				.HasConstraintName("FK_RealDonorProfileTbl_DonorBaseTbl");
		});

		modelBuilder.Entity<LegalDonorProfileTbl>(entity =>
		{
			entity.HasKey(e => e.LdonorId);
			entity.ToTable("LegalDonorProfileTbl");
			entity.Property(e => e.LdonorId).HasColumnName("LdonorID");
			entity.Property(e => e.DonorId).HasColumnName("DonorID");
			entity.Property(e => e.AgentNationalCode).HasColumnName("AgentNationalCode");
			entity.Property(e => e.AgentFirstName).HasColumnName("AgentFirstName");
			entity.Property(e => e.AgentLastName).HasColumnName("AgentLastName");
			entity.Property(e => e.AgentBirthDate).HasColumnName("AgentBirthDate");
			entity.Property(e => e.AgentGender).HasColumnName("AgentGender");
			entity.Property(e => e.CompanyName).HasColumnName("CompanyName");
			entity.Property(e => e.CompanyActivityField).HasColumnName("CompanyActivityField");
			entity.Property(e => e.CompanyNationalId).HasColumnName("CompanyNationalId");
			entity.Property(e => e.CompanyEmail).HasColumnName("CompanyEmail");
			entity.Property(e => e.ProvinceId).HasColumnName("ProvinceID");
			entity.Property(e => e.CityId).HasColumnName("CityID");
			entity.Property(e => e.PostalCode).HasColumnName("PostalCode");
			entity.Property(e => e.Address).HasColumnName("Address");
			entity.Property(e => e.AddressDetails).HasColumnName("AddressDetails");
			entity.Property(e => e.CreatedAt).HasColumnName("CreatedAt");
			entity.Property(e => e.UpdateAt).HasColumnName("UpdateAt");
			entity.Property(e => e.Skills).HasColumnName("Skills");

			entity.HasOne(d => d.Donor)
				.WithMany(p => p.LegalDonorProfileTbls)
				.HasForeignKey(d => d.DonorId)
				.HasConstraintName("FK_LegalDonorProfileTbl_DonorBaseTbl");
		});

		modelBuilder.Entity<UserTbl>(entity =>
		{
			entity.HasKey(e => e.UserId).HasName("PK__UserTbl__UserId");
			entity.ToTable("UserTbl");
			entity.Property(e => e.UserId).HasColumnName("UserId");
			entity.Property(e => e.Mobile).HasMaxLength(11);
			entity.Property(e => e.UserType).HasColumnName("UserType");
			entity.Property(e => e.DonorType).HasColumnName("DonorType");
			entity.Property(e => e.OrganizationId).HasColumnName("OrganizationId");
			entity.Property(e => e.IsActive).HasDefaultValue(true);
			entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("(getdate())");
		});

		// تنظیمات جدول LegalDonorTbl
		modelBuilder.Entity<LegalDonorTbl>(entity =>
		{
			entity.HasKey(e => e.LegalId);
			entity.ToTable("LegalDonorTbl");

			entity.Property(e => e.LegalId)
				.HasColumnName("LegalId")
				.UseIdentityColumn();

			entity.Property(e => e.UserId).HasColumnName("UserId");
			entity.Property(e => e.NationalId)
				.HasColumnName("NationalId")
				.HasMaxLength(11);
			entity.Property(e => e.CreatedAtUtc).HasColumnName("CreatedAtUtc");
			entity.Property(e => e.UpdatedAtUtc).HasColumnName("UpdatedAtUtc");
		});

		// تنظیمات جدول RealDonorTbl
		modelBuilder.Entity<RealDonorTbl>(entity =>
		{
			entity.HasKey(e => e.RealId);
			entity.ToTable("RealDonorTbl");

			entity.Property(e => e.RealId)
				.HasColumnName("RealId")
				.UseIdentityColumn();

			entity.Property(e => e.UserId).HasColumnName("UserId");
			entity.Property(e => e.NationalCode)
				.HasColumnName("NationalCode")
				.HasMaxLength(10);
			entity.Property(e => e.BirthDate)
				.HasColumnName("BirthDate")
				.HasMaxLength(10);
			entity.Property(e => e.CreatedAtUtc).HasColumnName("CreatedAtUtc");
			entity.Property(e => e.UpdatedAtUtc).HasColumnName("UpdatedAtUtc");
		});

		OnModelCreatingPartial(modelBuilder);
	}

	partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}