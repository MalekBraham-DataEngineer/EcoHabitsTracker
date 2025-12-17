using System;
using System.Collections.Generic;

namespace EcoTracker.Models;

public partial class User
{
    public int Id { get; set; }

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    /// <summary>
    /// 1=Civilian, 2=Partner, 3=Admin
    /// </summary>
    public sbyte Role { get; set; }

    public string? Phone { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<AuditLog> AuditLogAdmins { get; set; } = new List<AuditLog>();

    public virtual ICollection<AuditLog> AuditLogUsers { get; set; } = new List<AuditLog>();

    public virtual ICollection<EcoAction> EcoActionReviewedByAdmins { get; set; } = new List<EcoAction>();

    public virtual ICollection<EcoAction> EcoActionUsers { get; set; } = new List<EcoAction>();

    public virtual ICollection<PointTransaction> PointTransactionAdmins { get; set; } = new List<PointTransaction>();

    public virtual ICollection<PointTransaction> PointTransactionUsers { get; set; } = new List<PointTransaction>();

    public virtual ICollection<RewardRedemption> RewardRedemptions { get; set; } = new List<RewardRedemption>();

    public virtual ICollection<Reward> Rewards { get; set; } = new List<Reward>();
}
