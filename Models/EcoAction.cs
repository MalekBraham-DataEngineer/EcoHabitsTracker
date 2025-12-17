using System;
using System.Collections.Generic;

namespace EcoTracker.Models;

public partial class EcoAction
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string Category { get; set; } = null!;

    /// <summary>
    /// 1=Low, 2=Medium, 3=High
    /// </summary>
    public sbyte ImpactLevel { get; set; }

    /// <summary>
    /// 1=Pending, 2=Approved, 3=Rejected
    /// </summary>
    public sbyte Status { get; set; }

    public string? ProofImagePath { get; set; }

    public string? ReceiptPath { get; set; }

    public int? PointsAwarded { get; set; }

    public DateTime ActionDate { get; set; }

    public DateTime SubmittedAt { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public int? ReviewedByAdminId { get; set; }

    public string? RejectionReason { get; set; }

    public virtual ICollection<PointTransaction> PointTransactions { get; set; } = new List<PointTransaction>();

    public virtual User? ReviewedByAdmin { get; set; }

    public virtual User User { get; set; } = null!;
}
