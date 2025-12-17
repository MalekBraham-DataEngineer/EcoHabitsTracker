using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcoTracker.Models;
using System.Security.Cryptography;
using System.Text;

namespace EcoTracker.Controllers
{
    public class UsersController : BaseController
    {
        public UsersController(EcohabitsContext context) : base(context) { }

        // GET: Users (Admin only)
        public async Task<IActionResult> Index(string role = "")
        {
            if (!IsAdmin())
                return RedirectToAction("AccessDenied", "Account");

            IQueryable<User> usersQuery = _context.Users;

            if (!string.IsNullOrEmpty(role) && int.TryParse(role, out int roleId))
            {
                usersQuery = usersQuery.Where(u => u.Role == roleId);
            }

            var users = await usersQuery
                .OrderBy(u => u.Role)
                .ThenBy(u => u.LastName)
                .ToListAsync();

            ViewBag.SelectedRole = role;
            return View(users);
        }

        // GET: Users/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (!IsAdmin() || id == null)
                return RedirectToAction("AccessDenied", "Account");

            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            // Get user statistics
            ViewBag.TotalPoints = await _context.PointTransactions
                .Where(pt => pt.UserId == id)
                .SumAsync(pt => pt.Points);

            ViewBag.EcoActionsCount = await _context.EcoActions
                .CountAsync(e => e.UserId == id);

            ViewBag.ApprovedActions = await _context.EcoActions
                .CountAsync(e => e.UserId == id && e.Status == 2);

            ViewBag.RedemptionsCount = await _context.RewardRedemptions
                .CountAsync(r => r.UserId == id);

            return View(user);
        }

        // GET: Users/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (!IsAdmin() || id == null)
                return RedirectToAction("AccessDenied", "Account");

            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            return View(user);
        }

        // POST: Users/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, User user, bool? toggleActive = null)
        {
            if (!IsAdmin())
                return RedirectToAction("AccessDenied", "Account");

            if (id != user.Id)
                return NotFound();

            var existingUser = await _context.Users.FindAsync(id);
            if (existingUser == null)
                return NotFound();

            if (toggleActive.HasValue)
            {
                // Just toggle active status
                var oldStatus = existingUser.IsActive?.ToString() ?? "null";
                existingUser.IsActive = toggleActive.Value;

                _context.Update(existingUser);
                await _context.SaveChangesAsync();

                var action = toggleActive.Value ? "Activated" : "Deactivated";
                LogAudit($"User {action}",
                        $"User {action.ToLower()}: {existingUser.Email}",
                        "User",
                        existingUser.Id,
                        oldStatus,
                        toggleActive.Value.ToString());

                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                var oldValues = $"Role: {existingUser.Role}, Active: {existingUser.IsActive}";

                existingUser.FirstName = user.FirstName;
                existingUser.LastName = user.LastName;
                existingUser.Email = user.Email;
                existingUser.Phone = user.Phone;
                existingUser.Role = user.Role;
                existingUser.UpdatedAt = DateTime.Now;

                var newValues = $"Role: {existingUser.Role}, Active: {existingUser.IsActive}";

                _context.Update(existingUser);
                await _context.SaveChangesAsync();

                LogAudit("User Updated", $"User updated: {user.Email}", "User", user.Id, oldValues, newValues);

                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // GET: Users/AuditLogs
        public async Task<IActionResult> AuditLogs(DateTime? fromDate, DateTime? toDate)
        {
            if (!IsAdmin())
                return RedirectToAction("AccessDenied", "Account");

            IQueryable<AuditLog> logsQuery = _context.AuditLogs
                .Include(a => a.User)
                .Include(a => a.Admin)
                .OrderByDescending(a => a.CreatedAt);

            if (fromDate.HasValue)
            {
                logsQuery = logsQuery.Where(a => a.CreatedAt >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                logsQuery = logsQuery.Where(a => a.CreatedAt <= toDate.Value.AddDays(1));
            }

            var logs = await logsQuery.ToListAsync();

            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;
            return View(logs);
        }
    }
}