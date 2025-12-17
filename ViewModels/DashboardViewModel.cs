using EcoTracker.Models;

namespace EcoTracker.ViewModels
{
    public class DashboardViewModel
    {
        public DashboardStats Stats { get; set; } = new DashboardStats();
        public List<AuditLog> RecentAuditLogs { get; set; } = new List<AuditLog>();
        public List<EcoAction> RecentActions { get; set; } = new List<EcoAction>();
        public List<RewardRedemption> RecentRedemptions { get; set; } = new List<RewardRedemption>();
        public int TotalPoints { get; set; }
        public int AvailableRewards { get; set; }
        public int EcoActionsCount { get; set; }
        public int ApprovedActions { get; set; }
        public int PendingActions { get; set; }
        public PartnerStats PartnerStats { get; set; } = new PartnerStats(); // Add this
        public int PendingRedemptionsCount { get; set; }
        public string UserRole { get; set; } = string.Empty;
    }

    public class DashboardStats
    {
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int TotalEcoActions { get; set; }
        public int PendingEcoActions { get; set; }
        public int TotalRewards { get; set; }
        public int ActiveRewards { get; set; }
        public int TotalRedemptions { get; set; }
        public int PendingRedemptions { get; set; }
    }

    // Add this class for partner statistics
    public class PartnerStats
    {
        public int TotalRewards { get; set; }
        public int ActiveRewards { get; set; }
        public int TotalStock { get; set; }
        public int TotalRedemptions { get; set; }
    }
}