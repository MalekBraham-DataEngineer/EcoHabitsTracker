using System;
using System.Collections.Generic;

namespace EcoTracker.Models;

public partial class PointTransaction
{
    public int Id { get; set; }

    public int UserId { get; set; }

    /// <summary>
    /// 1=EcoAction, 2=RewardRedemption, 3=AdminAdjustment
    /// </summary>
    public sbyte TransactionType { get; set; }

    public int Points { get; set; }

    public int? EcoActionId { get; set; }

    public int? RedemptionId { get; set; }

    public string Description { get; set; } = null!;

    public DateTime TransactionDate { get; set; }

    public int? AdminId { get; set; }

    public virtual User? Admin { get; set; }

    public virtual EcoAction? EcoAction { get; set; }

    public virtual RewardRedemption? Redemption { get; set; }

    public virtual User User { get; set; } = null!;
}
