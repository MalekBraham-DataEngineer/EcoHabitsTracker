using System;
using System.Collections.Generic;

namespace EcoTracker.Models;

public partial class RewardRedemption
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int RewardId { get; set; }

    public int PointsUsed { get; set; }

    /// <summary>
    /// 1=Pending, 2=Completed, 3=Cancelled
    /// </summary>
    public sbyte Status { get; set; }

    public DateTime RedeemedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public string? RedemptionCode { get; set; }

    public string? Notes { get; set; }

    public virtual ICollection<PointTransaction> PointTransactions { get; set; } = new List<PointTransaction>();

    public virtual Reward Reward { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
