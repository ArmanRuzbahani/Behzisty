using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Participation.Domain.Models;

namespace Participation.Domain.DbContext;

public partial class ParticipationDbContext : Microsoft.EntityFrameworkCore.DbContext
{
    public ParticipationDbContext(DbContextOptions<ParticipationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BankTbl> BankTbls { get; set; }

    public virtual DbSet<CampaignGoalItemTbl> CampaignGoalItemTbls { get; set; }

    public virtual DbSet<CampaignGoalTbl> CampaignGoalTbls { get; set; }

    public virtual DbSet<CampaignGoalTypeTbl> CampaignGoalTypeTbls { get; set; }

    public virtual DbSet<CampaignProvinceTbl> CampaignProvinceTbls { get; set; }

    public virtual DbSet<CampaignTbl> CampaignTbls { get; set; }

    public virtual DbSet<CancelReasonTbl> CancelReasonTbls { get; set; }

    public virtual DbSet<CashCardTbl> CashCardTbls { get; set; }

    public virtual DbSet<CashTbl> CashTbls { get; set; }

    public virtual DbSet<CashTypeTbl> CashTypeTbls { get; set; }

    public virtual DbSet<CityTbl> CityTbls { get; set; }

    public virtual DbSet<ContributionBaseTbl> ContributionBaseTbls { get; set; }

    public virtual DbSet<ContributionCancelHistoryTbl> ContributionCancelHistoryTbls { get; set; }

    public virtual DbSet<ContributionCancelRequestTbl> ContributionCancelRequestTbls { get; set; }

    public virtual DbSet<ContributionPurposeTbl> ContributionPurposeTbls { get; set; }

    public virtual DbSet<FileTbl> FileTbls { get; set; }

    public virtual DbSet<MainItemCategoryTbl> MainItemCategoryTbls { get; set; }

    public virtual DbSet<MeasurementTbl> MeasurementTbls { get; set; }

    public virtual DbSet<NonCashTbl> NonCashTbls { get; set; }

    public virtual DbSet<ParticipationProvinceOptionTbl> ParticipationProvinceOptionTbls { get; set; }

    public virtual DbSet<PaymentAttemptTbl> PaymentAttemptTbls { get; set; }

    public virtual DbSet<PaymentCancelRequestTbl> PaymentCancelRequestTbls { get; set; }

    public virtual DbSet<PaymentGatewayAccountTbl> PaymentGatewayAccountTbls { get; set; }

    public virtual DbSet<PaymentGatewayProviderTbl> PaymentGatewayProviderTbls { get; set; }

    public virtual DbSet<ProvinceTbl> ProvinceTbls { get; set; }

    public virtual DbSet<ReceivedCheckTbl> ReceivedCheckTbls { get; set; }

    public virtual DbSet<ShoppingCardTbl> ShoppingCardTbls { get; set; }

    public virtual DbSet<ShoppingTbl> ShoppingTbls { get; set; }

    public virtual DbSet<SubItemCategoryTbl> SubItemCategoryTbls { get; set; }

    public virtual DbSet<USSDPaymentMethodTbl> USSDPaymentMethodTbls { get; set; }

    public virtual DbSet<USSDPaymentTbl> USSDPaymentTbls { get; set; }

    public virtual DbSet<USSDTbl> USSDTbls { get; set; }

    public virtual DbSet<UserRoleTbl> UserRoleTbls { get; set; }

    public virtual DbSet<UserTbl> UserTbls { get; set; }

	public virtual DbSet<RegisterNeedTbl> RegisterNeedTbls { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CampaignGoalItemTbl>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<CampaignGoalTbl>(entity =>
        {
            entity.HasOne(d => d.CampaignGoalItem).WithMany(p => p.CampaignGoalTbls)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_CampaignGoalTbl_CampaignGoalItemTbl");

            entity.HasOne(d => d.CampaignGoalType).WithMany(p => p.CampaignGoalTbls).HasConstraintName("FK_CampaignGoalTbl_CampaignGoalTbl");

            entity.HasOne(d => d.Campaign).WithMany(p => p.CampaignGoalTbls).HasConstraintName("FK_CampaignGoalTbl_CampaignGoalTypeTbl");
        });

        modelBuilder.Entity<CampaignProvinceTbl>(entity =>
        {
            entity.HasOne(d => d.Campaign).WithMany(p => p.CampaignProvinceTbls).HasConstraintName("FK_CampaignProvinceTbl_CampaignTbl");

            entity.HasOne(d => d.ParticipationProvinceOption).WithMany(p => p.CampaignProvinceTbls)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_CampaignProvinceTbl_CampaignProvinceTbl");
        });

        modelBuilder.Entity<CampaignTbl>(entity =>
        {
            entity.HasKey(e => e.CampaignID).HasName("PK_Campaign");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Province).WithMany(p => p.CampaignTbls).HasConstraintName("FK_Campaign_Province");
        });

        modelBuilder.Entity<CancelReasonTbl>(entity =>
        {
            entity.HasKey(e => e.CancelReasonID).HasName("PK_ReasonRejectTbl");
        });

        modelBuilder.Entity<CashCardTbl>(entity =>
        {
            entity.HasOne(d => d.Bank).WithMany(p => p.CashCardTbls)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_CashCardTbl_BankTbl");

            entity.HasOne(d => d.ContributionBase).WithMany(p => p.CashCardTbls).HasConstraintName("FK_CashCardTbl_ContributionBaseTbl");
        });

        modelBuilder.Entity<CashTbl>(entity =>
        {
            entity.HasOne(d => d.ContributionBase).WithOne(p => p.CashTbl).HasConstraintName("FK_CashTbl_ContributionBase");
        });

        modelBuilder.Entity<CashTypeTbl>(entity =>
        {
            entity.HasKey(e => e.CashTyeID).HasName("PK_CashContributionType");
        });

        modelBuilder.Entity<ContributionBaseTbl>(entity =>
        {
            entity.HasOne(d => d.Campaign).WithMany(p => p.ContributionBaseTbls)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ContributionBaseTbl_CampaignTbl");

            entity.HasOne(d => d.CashType).WithMany(p => p.ContributionBaseTbls).HasConstraintName("FK_ContributionBaseTbl_CashTypeTbl");

            entity.HasOne(d => d.ContributionPurpose).WithMany(p => p.ContributionBaseTbls)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ContributionBaseTbl_ContributionPurposeTbl");

            entity.HasOne(d => d.ParticipationProvinceOption).WithMany(p => p.ContributionBaseTbls)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ContributionBaseTbl_ParticipationProvinceOptionTbl");

            entity.HasOne(d => d.Province).WithMany(p => p.ContributionBaseTbls)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ContributionBaseTbl_ProvinceTbl");

            entity.HasOne(d => d.User).WithMany(p => p.ContributionBaseTbls).HasConstraintName("FK_ContributionBaseTbl_UserTbl");
        });

        modelBuilder.Entity<ContributionCancelHistoryTbl>(entity =>
        {
            entity.HasOne(d => d.CancelRequest).WithMany(p => p.ContributionCancelHistoryTbls).HasConstraintName("FK_ContributionCancelHistoryTbl_ContributionCancelRequestTbl");

            entity.HasOne(d => d.User).WithMany(p => p.ContributionCancelHistoryTbls)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ContributionCancelHistoryTbl_ContributionCancelHistoryTbl");
        });

        modelBuilder.Entity<ContributionCancelRequestTbl>(entity =>
        {
            entity.HasOne(d => d.CancelReason).WithMany(p => p.ContributionCancelRequestTbls)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ContributionCancelRequestTbl_ReasonRejectTbl");

            entity.HasOne(d => d.ContributionBase).WithMany(p => p.ContributionCancelRequestTbls).HasConstraintName("FK_ContributionCancelRequestTbl_ContributionBaseTbl");

            entity.HasOne(d => d.CurrentRole).WithMany(p => p.ContributionCancelRequestTbls).HasConstraintName("FK_ContributionCancelRequestTbl_UserRoleTbl");

            entity.HasOne(d => d.User).WithMany(p => p.ContributionCancelRequestTbls)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ContributionCancelRequestTbl_UserTbl");
        });

        modelBuilder.Entity<FileTbl>(entity =>
        {
            entity.HasOne(d => d.Campaign).WithMany(p => p.FileTbls)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_FileTbl_CampaignTbl");

            entity.HasOne(d => d.CancelRequest).WithMany(p => p.FileTbls).HasConstraintName("FK_FileTbl_ContributionCancelRequestTbl");

            entity.HasOne(d => d.ReceivedCheck).WithMany(p => p.FileTbls).HasConstraintName("FK_FileTbl_ReceivedCheckTbl");
        });

        modelBuilder.Entity<NonCashTbl>(entity =>
        {
            entity.HasKey(e => e.NonCashID).HasName("PK_NonCashCardTbl");

            entity.HasOne(d => d.ContributionBase).WithMany(p => p.NonCashTbls).HasConstraintName("FK_NonCashCardTbl_ContributionBaseTbl");

            entity.HasOne(d => d.MainItemCategory).WithMany(p => p.NonCashTbls)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NonCashCardTbl_MainItemCategoryTbl");

            entity.HasOne(d => d.SubItemCategory).WithMany(p => p.NonCashTbls).HasConstraintName("FK_NonCashCardTbl_SubItemCategoryTbl");
        });

        modelBuilder.Entity<ParticipationProvinceOptionTbl>(entity =>
        {
            entity.HasKey(e => e.ParticipationProvinceOptionID).HasName("PK_ParticipationProvinceOption");

            entity.HasIndex(e => e.IsHeadquarters, "UX_PPO_Headquarters")
                .IsUnique()
                .HasFilter("([IsHeadquarters]=(1))");

            entity.HasIndex(e => e.ProvinceID, "UX_PPO_ProvinceID")
                .IsUnique()
                .HasFilter("([ProvinceID] IS NOT NULL)");

            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Province).WithOne(p => p.ParticipationProvinceOptionTbl).HasConstraintName("FK_PPO_Province");
        });

        modelBuilder.Entity<PaymentAttemptTbl>(entity =>
        {
            entity.HasOne(d => d.ContributionBase).WithMany(p => p.PaymentAttemptTbls)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PaymentAttemptTbl_ContributionBaseTbl");

            entity.HasOne(d => d.PaymentGatewayAccount).WithMany(p => p.PaymentAttemptTbls).HasConstraintName("FK_PaymentAttemptTbl_PaymentGatewayAccountTbl");
        });

        modelBuilder.Entity<PaymentCancelRequestTbl>(entity =>
        {
            entity.HasOne(d => d.ContributionBase).WithMany(p => p.PaymentCancelRequestTbls).HasConstraintName("FK_PaymentCancelRequestTbl_ContributionBaseTbl");

            entity.HasOne(d => d.CurrentRole).WithMany(p => p.PaymentCancelRequestTbls)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PaymentCancelRequestTbl_UserRoleTbl");

            entity.HasOne(d => d.Payment).WithMany(p => p.PaymentCancelRequestTbls)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PaymentCancelRequestTbl_PaymentAttemptTbl");
        });

        modelBuilder.Entity<PaymentGatewayAccountTbl>(entity =>
        {
            entity.HasOne(d => d.ParticipationProvinceOption).WithMany(p => p.PaymentGatewayAccountTbls).HasConstraintName("FK_PaymentGatewayAccountTbl_ParticipationProvinceOptionTbl");

            entity.HasOne(d => d.PaymentGatewayProvider).WithMany(p => p.PaymentGatewayAccountTbls).HasConstraintName("FK_PaymentGatewayAccountTbl_PaymentGatewayProviderTbl");
        });

        modelBuilder.Entity<ProvinceTbl>(entity =>
        {
            entity.HasKey(e => e.ProvinceID).HasName("PK__Province__FD0A6FA3263C5E65");
        });

        modelBuilder.Entity<ReceivedCheckTbl>(entity =>
        {
            entity.HasOne(d => d.ContributionBase).WithMany(p => p.ReceivedCheckTbls).HasConstraintName("FK_ReceivedCheckTbl_ContributionBaseTbl");
        });

        modelBuilder.Entity<ShoppingCardTbl>(entity =>
        {
            entity.HasOne(d => d.ContributionBase).WithMany(p => p.ShoppingCardTbls).HasConstraintName("FK_ShoppingCardTbl_ContributionBaseTbl");

            entity.HasOne(d => d.Shopping).WithMany(p => p.ShoppingCardTbls).HasConstraintName("FK_ShoppingCardTbl_ShoppingTbl");
        });

        modelBuilder.Entity<USSDPaymentMethodTbl>(entity =>
        {
            entity.HasKey(e => e.UssdPaymentMethodID).HasName("PK_USSDPaymentMethodID");
        });

        modelBuilder.Entity<USSDPaymentTbl>(entity =>
        {
            entity.HasOne(d => d.Ussd).WithMany(p => p.USSDPaymentTbls).HasConstraintName("FK_USSDPaymentTbl_USSDTbl");

            entity.HasOne(d => d.UssdPaymentMethod).WithMany(p => p.USSDPaymentTbls).HasConstraintName("FK_USSDPaymentTbl_USSDPaymentMethodTbl");
        });

        modelBuilder.Entity<USSDTbl>(entity =>
        {
            entity.HasOne(d => d.ContributionBase).WithMany(p => p.USSDTbls).HasConstraintName("FK_USSDTbl_ContributionBaseTbl");
        });

        modelBuilder.Entity<UserTbl>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__UserTbl__3214EC07F0BA1FB1");

            entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.UserRole).WithMany(p => p.UserTbls).HasConstraintName("FK_UserTbl_UserRoleTbl");
        });
        modelBuilder.HasSequence("ContributionReceiptSequence").StartsAt(500000L);

		modelBuilder.Entity<RegisterNeedTbl>(entity =>
		{
			entity.ToTable("RegisterNeedTbl");

			entity.Property(e => e.CreatedAt).HasColumnType("datetime");
			entity.Property(e => e.ProductName)
				.HasMaxLength(200)
				.HasColumnName("productName");
		});

		OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
