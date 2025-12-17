using System.Security.Cryptography;
using System.Text;
using EcoTracker.Models;
using EcoTracker.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoTracker.Controllers
{
    public class RewardsController : BaseController
    {
        public RewardsController(EcohabitsContext context) : base(context) { }

        // GET: Rewards (for civilians - browse rewards)
        public async Task<IActionResult> Index()
        {
            var now = DateTime.Now;
            var rewards = await _context.Rewards
                .Include(r => r.Partner)
                .Where(r => r.IsActive == true &&
                           r.StartDate <= now &&
                           (r.EndDate == null || r.EndDate >= now) &&
                           r.StockQuantity > 0)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            // Get user's current points if logged in
            if (CurrentUserId.HasValue)
            {
                var totalPoints = await _context.PointTransactions
                    .Where(pt => pt.UserId == CurrentUserId.Value)
                    .SumAsync(pt => pt.Points);

                ViewBag.UserPoints = totalPoints;
            }

            return View(rewards);
        }

        // GET: Rewards/PartnerIndex (for partners - their rewards)
        public async Task<IActionResult> PartnerIndex()
        {
            if (!IsPartner())
                return RedirectToAction("AccessDenied", "Account");

            var rewards = await _context.Rewards
                .Include(r => r.Partner)
                .Where(r => r.PartnerId == CurrentUserId!.Value)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(rewards);
        }

        // GET: Rewards/Create (for partners)
        public IActionResult Create()
        {
            if (!IsPartner())
                return RedirectToAction("AccessDenied", "Account");

            var model = new RewardViewModel
            {
                StartDate = DateTime.Today
            };

            return View(model);
        }

        // POST: Rewards/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RewardViewModel model)
        {
            if (!IsPartner())
                return RedirectToAction("AccessDenied", "Account");

            if (ModelState.IsValid)
            {
                var reward = new Reward
                {
                    PartnerId = CurrentUserId!.Value,
                    Title = model.Title,
                    Description = model.Description,
                    PointCost = model.PointCost,
                    StockQuantity = model.StockQuantity,
                    RewardType = model.RewardType,
                    TermsConditions = model.TermsConditions,
                    StartDate = model.StartDate,
                    EndDate = model.EndDate,
                    IsActive = model.IsActive,
                    CreatedAt = DateTime.Now
                };

                _context.Rewards.Add(reward);
                await _context.SaveChangesAsync();

                LogAudit("Reward Created", $"New reward created: {reward.Title}", "Reward", reward.Id);

                return RedirectToAction(nameof(PartnerIndex));
            }
            return View(model);
        }


        // GET: Rewards/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (!IsPartner() || id == null)
                return RedirectToAction("AccessDenied", "Account");

            var reward = await _context.Rewards.FindAsync(id);
            if (reward == null || reward.PartnerId != CurrentUserId!.Value)
                return NotFound();

            return View(reward);
        }

        // POST: Rewards/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Reward reward)
        {
            if (!IsPartner())
                return RedirectToAction("AccessDenied", "Account");

            if (id != reward.Id)
                return NotFound();

            var existingReward = await _context.Rewards.FindAsync(id);
            if (existingReward == null || existingReward.PartnerId != CurrentUserId!.Value)
                return NotFound();

            if (ModelState.IsValid)
            {
                var oldValues = $"Title: {existingReward.Title}, Points: {existingReward.PointCost}, Stock: {existingReward.StockQuantity}";

                existingReward.Title = reward.Title;
                existingReward.Description = reward.Description;
                existingReward.PointCost = reward.PointCost;
                existingReward.StockQuantity = reward.StockQuantity;
                existingReward.RewardType = reward.RewardType;
                existingReward.TermsConditions = reward.TermsConditions;
                existingReward.StartDate = reward.StartDate;
                existingReward.EndDate = reward.EndDate;
                existingReward.IsActive = reward.IsActive;

                var newValues = $"Title: {existingReward.Title}, Points: {existingReward.PointCost}, Stock: {existingReward.StockQuantity}";

                _context.Update(existingReward);
                await _context.SaveChangesAsync();

                LogAudit("Reward Updated", $"Reward updated: {reward.Title}", "Reward", reward.Id, oldValues, newValues);

                return RedirectToAction(nameof(PartnerIndex));
            }
            return View(reward);
        }

        // GET: Rewards/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var reward = await _context.Rewards
                .Include(r => r.Partner)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reward == null)
                return NotFound();

            // Get user's current points if logged in
            if (CurrentUserId.HasValue)
            {
                var totalPoints = await _context.PointTransactions
                    .Where(pt => pt.UserId == CurrentUserId.Value)
                    .SumAsync(pt => pt.Points);

                ViewBag.UserPoints = totalPoints;
                ViewBag.CanRedeem = totalPoints >= reward.PointCost && reward.StockQuantity > 0;
            }

            return View(reward);
        }
    }
}