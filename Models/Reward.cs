using System;
using System.Collections.Generic;

namespace EcoTracker.Models;

public partial class Reward
{
    public int Id { get; set; }

    public int PartnerId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public int PointCost { get; set; }

    public int StockQuantity { get; set; }

    public string RewardType { get; set; } = null!;

    public string? TermsConditions { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User Partner { get; set; } = null!;

    public virtual ICollection<RewardRedemption> RewardRedemptions { get; set; } = new List<RewardRedemption>();
}
