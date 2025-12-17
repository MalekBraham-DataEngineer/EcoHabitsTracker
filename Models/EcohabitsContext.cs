using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace EcoTracker.Models;

public partial class EcohabitsContext : DbContext
{
    public EcohabitsContext()
    {
    }

    public EcohabitsContext(DbContextOptions<EcohabitsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<EcoAction> EcoActions { get; set; }

    public virtual DbSet<PointTransaction> PointTransactions { get; set; }

    public virtual DbSet<Reward> Rewards { get; set; }

    public virtual DbSet<RewardRedemption> RewardRedemptions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    /*protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
      => optionsBuilder.UseMySql("server=localhost;database=ecohabits;user=root;treattinyasboolean=true", Microsoft.EntityFrameworkCore.ServerVersion.Parse("10.4.32-mariadb"));*/

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("audit_logs");

            entity.HasIndex(e => e.AdminId, "fk_audit_admin");

            entity.HasIndex(e => e.UserId, "fk_audit_user");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Action)
                .HasMaxLength(100)
                .HasColumnName("action");
            entity.Property(e => e.AdminId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasColumnName("description");
            entity.Property(e => e.EntityId)
                .HasColumnType("int(11)")
                .HasColumnName("entity_id");
            entity.Property(e => e.EntityType)
                .HasMaxLength(50)
                .HasColumnName("entity_type");
            entity.Property(e => e.IpAddress)
                .HasMaxLength(100)
                .HasColumnName("ip_address");
            entity.Property(e => e.NewValues)
                .HasMaxLength(2000)
                .HasColumnName("new_values");
            entity.Property(e => e.OldValues)
                .HasMaxLength(2000)
                .HasColumnName("old_values");
            entity.Property(e => e.UserId)
                .HasColumnType("int(11)")
                .HasColumnName("user_id");

            entity.HasOne(d => d.Admin).WithMany(p => p.AuditLogAdmins)
                .HasForeignKey(d => d.AdminId)
                .HasConstraintName("fk_audit_admin");

            entity.HasOne(d => d.User).WithMany(p => p.AuditLogUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_audit_user");
        });

        modelBuilder.Entity<EcoAction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("eco_actions");

            entity.HasIndex(e => e.ReviewedByAdminId, "fk_ecoaction_admin");

            entity.HasIndex(e => e.UserId, "fk_ecoaction_user");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.ActionDate)
                .HasColumnType("datetime")
                .HasColumnName("action_date");
            entity.Property(e => e.Category)
                .HasMaxLength(50)
                .HasColumnName("category");
            entity.Property(e => e.Description)
                .HasMaxLength(1000)
                .HasColumnName("description");
            entity.Property(e => e.ImpactLevel)
                .HasComment("1=Low, 2=Medium, 3=High")
                .HasColumnType("tinyint(4)")
                .HasColumnName("impact_level");
            entity.Property(e => e.PointsAwarded)
                .HasColumnType("int(11)")
                .HasColumnName("points_awarded");
            entity.Property(e => e.ProofImagePath)
                .HasMaxLength(500)
                .HasColumnName("proof_image_path");
            entity.Property(e => e.ReceiptPath)
                .HasMaxLength(500)
                .HasColumnName("receipt_path");
            entity.Property(e => e.RejectionReason)
                .HasMaxLength(500)
                .HasColumnName("rejection_reason");
            entity.Property(e => e.ReviewedAt)
                .HasColumnType("datetime")
                .HasColumnName("reviewed_at");
            entity.Property(e => e.ReviewedByAdminId)
                .HasColumnType("int(11)")
                .HasColumnName("reviewed_by_admin_id");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'1'")
                .HasComment("1=Pending, 2=Approved, 3=Rejected")
                .HasColumnType("tinyint(4)")
                .HasColumnName("status");
            entity.Property(e => e.SubmittedAt)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("submitted_at");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.UserId)
                .HasColumnType("int(11)")
                .HasColumnName("user_id");

            entity.HasOne(d => d.ReviewedByAdmin).WithMany(p => p.EcoActionReviewedByAdmins)
                .HasForeignKey(d => d.ReviewedByAdminId)
                .HasConstraintName("fk_ecoaction_admin");

            entity.HasOne(d => d.User).WithMany(p => p.EcoActionUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ecoaction_user");
        });

        modelBuilder.Entity<PointTransaction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("point_transactions");

            entity.HasIndex(e => e.AdminId, "fk_transaction_admin");

            entity.HasIndex(e => e.EcoActionId, "fk_transaction_ecoaction");

            entity.HasIndex(e => e.RedemptionId, "fk_transaction_redemption");

            entity.HasIndex(e => e.UserId, "fk_transaction_user");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_id");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasColumnName("description");
            entity.Property(e => e.EcoActionId)
                .HasColumnType("int(11)")
                .HasColumnName("eco_action_id");
            entity.Property(e => e.Points)
                .HasColumnType("int(11)")
                .HasColumnName("points");
            entity.Property(e => e.RedemptionId)
                .HasColumnType("int(11)")
                .HasColumnName("redemption_id");
            entity.Property(e => e.TransactionDate)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("transaction_date");
            entity.Property(e => e.TransactionType)
                .HasComment("1=EcoAction, 2=RewardRedemption, 3=AdminAdjustment")
                .HasColumnType("tinyint(4)")
                .HasColumnName("transaction_type");
            entity.Property(e => e.UserId)
                .HasColumnType("int(11)")
                .HasColumnName("user_id");

            entity.HasOne(d => d.Admin).WithMany(p => p.PointTransactionAdmins)
                .HasForeignKey(d => d.AdminId)
                .HasConstraintName("fk_transaction_admin");

            entity.HasOne(d => d.EcoAction).WithMany(p => p.PointTransactions)
                .HasForeignKey(d => d.EcoActionId)
                .HasConstraintName("fk_transaction_ecoaction");

            entity.HasOne(d => d.Redemption).WithMany(p => p.PointTransactions)
                .HasForeignKey(d => d.RedemptionId)
                .HasConstraintName("fk_transaction_redemption");

            entity.HasOne(d => d.User).WithMany(p => p.PointTransactionUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_transaction_user");
        });

        modelBuilder.Entity<Reward>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("rewards");

            entity.HasIndex(e => e.PartnerId, "fk_reward_partner");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasMaxLength(1000)
                .HasColumnName("description");
            entity.Property(e => e.EndDate)
                .HasColumnType("datetime")
                .HasColumnName("end_date");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");
            entity.Property(e => e.PartnerId)
                .HasColumnType("int(11)")
                .HasColumnName("partner_id");
            entity.Property(e => e.PointCost)
                .HasColumnType("int(11)")
                .HasColumnName("point_cost");
            entity.Property(e => e.RewardType)
                .HasMaxLength(100)
                .HasColumnName("reward_type");
            entity.Property(e => e.StartDate)
                .HasColumnType("datetime")
                .HasColumnName("start_date");
            entity.Property(e => e.StockQuantity)
                .HasColumnType("int(11)")
                .HasColumnName("stock_quantity");
            entity.Property(e => e.TermsConditions)
                .HasMaxLength(500)
                .HasColumnName("terms_conditions");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");

            entity.HasOne(d => d.Partner).WithMany(p => p.Rewards)
                .HasForeignKey(d => d.PartnerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reward_partner");
        });

        modelBuilder.Entity<RewardRedemption>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("reward_redemptions");

            entity.HasIndex(e => e.RewardId, "fk_redemption_reward");

            entity.HasIndex(e => e.UserId, "fk_redemption_user");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.CompletedAt)
                .HasColumnType("datetime")
                .HasColumnName("completed_at");
            entity.Property(e => e.Notes)
                .HasMaxLength(1000)
                .HasColumnName("notes");
            entity.Property(e => e.PointsUsed)
                .HasColumnType("int(11)")
                .HasColumnName("points_used");
            entity.Property(e => e.RedeemedAt)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("redeemed_at");
            entity.Property(e => e.RedemptionCode)
                .HasMaxLength(500)
                .HasColumnName("redemption_code");
            entity.Property(e => e.RewardId)
                .HasColumnType("int(11)")
                .HasColumnName("reward_id");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'1'")
                .HasComment("1=Pending, 2=Completed, 3=Cancelled")
                .HasColumnType("tinyint(4)")
                .HasColumnName("status");
            entity.Property(e => e.UserId)
                .HasColumnType("int(11)")
                .HasColumnName("user_id");

            entity.HasOne(d => d.Reward).WithMany(p => p.RewardRedemptions)
                .HasForeignKey(d => d.RewardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_redemption_reward");

            entity.HasOne(d => d.User).WithMany(p => p.RewardRedemptions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_redemption_user");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "email").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .HasColumnName("first_name");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .HasColumnName("last_name");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(200)
                .HasColumnName("password_hash");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.Role)
                .HasComment("1=Civilian, 2=Partner, 3=Admin")
                .HasColumnType("tinyint(4)")
                .HasColumnName("role");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
