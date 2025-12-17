using System.Security.Cryptography;
using System.Text;
using EcoTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Elfie.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
namespace EcoTracker.Controllers
{
    public class RedemptionsController : BaseController
    {
        private readonly ILogger<RedemptionsController> _logger;

        public RedemptionsController(EcohabitsContext context, ILogger<RedemptionsController> logger) : base(context)
        {
            _logger = logger;
        }
        // GET: Redemptions/MyRedemptions (for civilians)
        public async Task<IActionResult> MyRedemptions()
        {
            if (!CurrentUserId.HasValue)
                return RedirectToAction("Login", "Account");

            var redemptions = await _context.RewardRedemptions
                .Include(r => r.Reward)
                .ThenInclude(r => r.Partner)
                .Where(r => r.UserId == CurrentUserId.Value)
                .OrderByDescending(r => r.RedeemedAt)
                .ToListAsync();

            return View(redemptions);
        }

        // POST: Redemptions/Redeem/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Redeem(int rewardId)
        {
            if (!CurrentUserId.HasValue)
                return RedirectToAction("Login", "Account");

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var reward = await _context.Rewards.FindAsync(rewardId);
                if (reward == null || reward.StockQuantity <= 0 || !reward.IsActive == true)
                    return NotFound();

                // Check user's points
                var totalPoints = await _context.PointTransactions
                    .Where(pt => pt.UserId == CurrentUserId.Value)
                    .SumAsync(pt => pt.Points);

                if (totalPoints < reward.PointCost)
                {
                    TempData["ErrorMessage"] = "Insufficient points to redeem this reward.";
                    return RedirectToAction("Details", "Rewards", new { id = rewardId });
                }

                // Create redemption
                var redemption = new RewardRedemption
                {
                    UserId = CurrentUserId.Value,
                    RewardId = rewardId,
                    PointsUsed = reward.PointCost,
                    Status = 1, // Pending
                    RedeemedAt = DateTime.Now,
                    RedemptionCode = GenerateRedemptionCode()
                };

                _context.RewardRedemptions.Add(redemption);
                await _context.SaveChangesAsync(); // Save to get ID

                // Reduce stock
                reward.StockQuantity--;

                // Create point transaction (negative points)
                var transactionRecord = new PointTransaction
                {
                    UserId = CurrentUserId.Value,
                    TransactionType = 2, // RewardRedemption
                    Points = -reward.PointCost,
                    RedemptionId = redemption.Id,
                    Description = $"Points used for reward: {reward.Title}",
                    TransactionDate = DateTime.Now
                };

                _context.PointTransactions.Add(transactionRecord);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                LogAudit("Reward Redeemed", $"Reward redeemed: {reward.Title}", "RewardRedemption", redemption.Id);

                TempData["SuccessMessage"] = $"Reward redeemed successfully! Your redemption code is: {redemption.RedemptionCode}";
                return RedirectToAction(nameof(MyRedemptions));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error redeeming reward");
                TempData["ErrorMessage"] = "An error occurred while redeeming the reward.";
                return RedirectToAction("Details", "Rewards", new { id = rewardId });
            }
        }

        // GET: Redemptions/PartnerRedemptions (for partners)
        public async Task<IActionResult> PartnerRedemptions(string status = "1")
        {
            if (!IsPartner())
                return RedirectToAction("AccessDenied", "Account");

            var statusCode = byte.Parse(status!);
            var redemptions = await _context.RewardRedemptions
                .Include(r => r.Reward)
                .Include(r => r.User)
                .Where(r => r.Reward.PartnerId == CurrentUserId!.Value && r.Status == statusCode)
                .OrderByDescending(r => r.RedeemedAt)
                .ToListAsync();

            ViewBag.Status = status;
            return View(redemptions);
        }

        // POST: Redemptions/Complete/5 (for partners)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complete(int id, string notes = "")
        {
            if (!IsPartner())
                return RedirectToAction("AccessDenied", "Account");

            var redemption = await _context.RewardRedemptions
                .Include(r => r.Reward)
                .FirstOrDefaultAsync(r => r.Id == id && r.Reward.PartnerId == CurrentUserId);

            if (redemption == null)
                return NotFound();

            var oldStatus = redemption.Status;
            redemption.Status = 2; // Completed
            redemption.CompletedAt = DateTime.Now;
            redemption.Notes = notes;

            _context.Update(redemption);
            await _context.SaveChangesAsync();

            LogAudit("Redemption Completed", $"Redemption completed for reward: {redemption.Reward.Title}", "RewardRedemption", redemption.Id, oldStatus.ToString(), "2");

            return RedirectToAction(nameof(PartnerRedemptions));
        }

        private string GenerateRedemptionCode()
        {
            return "ECO-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
        }
    }
}