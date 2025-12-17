using System.Security.Cryptography;
using System.Text;
using EcoTracker.Models;
using EcoTracker.Services;
using EcoTracker.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoTracker.Controllers
{
    public class DashboardController : BaseController
    {
        private readonly ILogger<DashboardController> _logger;
        private readonly IPointService _pointService;

        public DashboardController(EcohabitsContext context, ILogger<DashboardController> logger, IPointService pointService) : base(context) { _logger = logger; _pointService = pointService;
        }

        public async Task<IActionResult> Index()
        {
            if (!CurrentUserId.HasValue)
                return RedirectToAction("Login", "Account");

            try
            {
                switch (CurrentUserRole)
                {
                    case "1": // Civilian
                        return await CivilianDashboard();
                    case "2": // Partner
                        return await PartnerDashboard();
                    case "3": // Admin
                        return await AdminDashboard();
                    default:
                        return RedirectToAction("Login", "Account");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dashboard for user {UserId}", CurrentUserId.Value);
                TempData["ErrorMessage"] = "An error occurred while loading your dashboard.";
                return RedirectToAction("Index", "Home");
            }
        }

        private async Task<IActionResult> CivilianDashboard()
        {
            var userId = CurrentUserId!.Value;

            try
            {
                // Calculate total points - handle null results
                var totalPoints = await _context.PointTransactions
                    .Where(pt => pt.UserId == userId)
                    .SumAsync(pt => (int?)pt.Points) ?? 0;

                // Get recent eco-actions
                var recentActions = await _context.EcoActions
                    .Where(e => e.UserId == userId)
                    .OrderByDescending(e => e.SubmittedAt)
                    .Take(5)
                    .ToListAsync();

                // Get available rewards count
                var now = DateTime.Now;
                var availableRewards = await _context.Rewards
                    .CountAsync(r => r.IsActive == true &&
                                    r.StartDate <= now &&
                                    (r.EndDate == null || r.EndDate >= now) &&
                                    r.StockQuantity > 0 &&
                                    r.PointCost <= totalPoints);

                // Get counts for dashboard
                var ecoActionsCount = await _context.EcoActions
                    .CountAsync(e => e.UserId == userId);

                var approvedActions = await _context.EcoActions
                    .CountAsync(e => e.UserId == userId && e.Status == 2);

                var pendingActions = await _context.EcoActions
                    .CountAsync(e => e.UserId == userId && e.Status == 1);

                // Set ViewBag values
                ViewBag.TotalPoints = totalPoints;
                ViewBag.RecentActions = recentActions ?? new List<EcoAction>();
                ViewBag.AvailableRewards = availableRewards;
                ViewBag.EcoActionsCount = ecoActionsCount;
                ViewBag.ApprovedActions = approvedActions;
                ViewBag.PendingActions = pendingActions;

                return View("CivilianDashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading civilian dashboard for user {UserId}", userId);

                // Set default values
                ViewBag.TotalPoints = 0;
                ViewBag.RecentActions = new List<EcoAction>();
                ViewBag.AvailableRewards = 0;
                ViewBag.EcoActionsCount = 0;
                ViewBag.ApprovedActions = 0;
                ViewBag.PendingActions = 0;

                TempData["ErrorMessage"] = "An error occurred while loading your dashboard.";
                return View("CivilianDashboard");
            }
        }
        private async Task<IActionResult> PartnerDashboard()
        {
            var partnerId = CurrentUserId!.Value;
            var model = new DashboardViewModel();

            try
            {
                // Get partner's rewards statistics
                var rewardsStats = await _context.Rewards
                    .Where(r => r.PartnerId == partnerId)
                    .GroupBy(r => 1)
                    .Select(g => new PartnerStats
                    {
                        TotalRewards = g.Count(),
                        ActiveRewards = g.Count(r => r.IsActive == true),
                        TotalStock = g.Sum(r => r.StockQuantity),
                        TotalRedemptions = _context.RewardRedemptions
                            .Count(rr => g.Select(r => r.Id).Contains(rr.RewardId))
                    })
                    .FirstOrDefaultAsync();

                model.PartnerStats = rewardsStats ?? new PartnerStats();

                // Get recent redemptions
                model.RecentRedemptions = await _context.RewardRedemptions
                    .Include(rr => rr.Reward)
                    .Include(rr => rr.User)
                    .Where(rr => rr.Reward.PartnerId == partnerId)
                    .OrderByDescending(rr => rr.RedeemedAt)
                    .Take(5)
                    .ToListAsync();

                // Get pending redemptions count
                model.PendingRedemptionsCount = await _context.RewardRedemptions
                    .Include(rr => rr.Reward)
                    .CountAsync(rr => rr.Reward.PartnerId == partnerId && rr.Status == 1);

                model.UserRole = "Partner";

                return View("PartnerDashboard", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading partner dashboard for user {PartnerId}", partnerId);
                TempData["ErrorMessage"] = "An error occurred while loading the dashboard.";
                return View("PartnerDashboard", model);
            }
        }

        private async Task<IActionResult> AdminDashboard()
        {
            var model = new DashboardViewModel();

            try
            {
                // Get platform statistics
                model.Stats = new DashboardStats

                {
                    TotalUsers = await _context.Users.CountAsync(),
                    ActiveUsers = await _context.Users.CountAsync(u => u.IsActive == true),
                    TotalEcoActions = await _context.EcoActions.CountAsync(),
                    PendingEcoActions = await _context.EcoActions.CountAsync(e => e.Status == 1),
                    TotalRewards = await _context.Rewards.CountAsync(),
                    ActiveRewards = await _context.Rewards.CountAsync(r => r.IsActive == true),
                    TotalRedemptions = await _context.RewardRedemptions.CountAsync(),
                    PendingRedemptions = await _context.RewardRedemptions.CountAsync(rr => rr.Status == 1)
                };

                // Get recent activities
                model.RecentAuditLogs = await _context.AuditLogs
                            .Include(a => a.User)
                    .Include(a => a.Admin)
                    .OrderByDescending(a => a.CreatedAt)
                    .Take(10)
                    .ToListAsync();

                model.UserRole = "Admin";

                return View("AdminDashboard", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading admin dashboard");

                // Set default values on error
                model.Stats = new DashboardStats();
                model.RecentAuditLogs = new List<AuditLog>();

                TempData["ErrorMessage"] = "An error occurred while loading the dashboard.";
                return View("AdminDashboard",model);
            }
        }
    }
}