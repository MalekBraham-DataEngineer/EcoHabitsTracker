using System;
using System.Collections.Generic;

namespace EcoTracker.Models;

public partial class AuditLog
{
    public int Id { get; set; }

    public string Action { get; set; } = null!;

    public string? Description { get; set; }

    public int? UserId { get; set; }

    public int? AdminId { get; set; }

    public string? EntityType { get; set; }

    public int? EntityId { get; set; }

    public string? OldValues { get; set; }

    public string? NewValues { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? IpAddress { get; set; }

    public virtual User? Admin { get; set; }

    public virtual User? User { get; set; }
}
