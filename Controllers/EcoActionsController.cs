using System.Security.Cryptography;
using System.Text;
using EcoTracker.Models;
using EcoTracker.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoTracker.Controllers
{
    public class EcoActionsController : BaseController
    {
        private readonly IWebHostEnvironment _environment;

        public EcoActionsController(EcohabitsContext context, IWebHostEnvironment environment) : base(context)
        {
            _environment = environment;
        }

        // GET: EcoActions (for civilians - their own actions)
        public async Task<IActionResult> Index()
        {
            if (!CurrentUserId.HasValue)
                return RedirectToAction("Login", "Account");

            var ecoActions = await _context.EcoActions
                .Include(e => e.User)
                .Where(e => e.UserId == CurrentUserId.Value)
                .OrderByDescending(e => e.SubmittedAt)
                .ToListAsync();

            return View(ecoActions);
        }

        // GET: EcoActions/AdminIndex (for admins - all actions)
        public async Task<IActionResult> AdminIndex(string status = "1")
        {
            if (!IsAdmin())
                return RedirectToAction("AccessDenied", "Account");

            var statusCode = byte.Parse(status);
            var ecoActions = await _context.EcoActions
                .Include(e => e.User)
                .Include(e => e.ReviewedByAdmin)
                .Where(e => e.Status == statusCode)
                .OrderByDescending(e => e.SubmittedAt)
                .ToListAsync();

            ViewBag.Status = status;
            return View(ecoActions);
        }

        // GET: EcoActions/Create
        public IActionResult Create()
        {
            if (!IsCivilian())
                return RedirectToAction("AccessDenied", "Account");

            return View(new EcoActionViewModel());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm] EcoActionViewModel model)
        {
            Console.WriteLine($"Form submitted. ModelState.IsValid: {ModelState.IsValid}");
            Console.WriteLine($"Title: {model.Title}");
            Console.WriteLine($"ProofImage is null: {model.ProofImage == null}");
            Console.WriteLine($"ProofImage length: {model.ProofImage?.Length ?? 0}");
            if (!CurrentUserId.HasValue)
                return RedirectToAction("Login", "Account");

            if (!IsCivilian())
                return RedirectToAction("AccessDenied", "Account");

            if (ModelState.IsValid)
            {
                try
                {
                    var ecoAction = new EcoAction
                    {
                        UserId = CurrentUserId.Value,
                        Title = model.Title,
                        Description = model.Description ?? string.Empty,
                        Category = model.Category,
                        ImpactLevel = (sbyte)model.ImpactLevel,
                        ActionDate = model.ActionDate,
                        SubmittedAt = DateTime.Now,
                        Status = 1 // Pending
                    };

                    // Calculate points based on impact level
                    ecoAction.PointsAwarded = model.ImpactLevel switch
                    {
                        1 => 10, // Low impact
                        2 => 25, // Medium impact
                        3 => 50, // High impact
                        _ => 10
                    };

                    // Handle proof image upload - use model.ProofImage
                    if (model.ProofImage != null && model.ProofImage.Length > 0)
                    {
                        // Validate file
                        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                        var fileExtension = Path.GetExtension(model.ProofImage.FileName).ToLowerInvariant();

                        if (!allowedExtensions.Contains(fileExtension))
                        {
                            ModelState.AddModelError("ProofImage", "Only image files are allowed (jpg, jpeg, png, gif)");
                            return View(model);
                        }

                        // Check file size (max 5MB)
                        if (model.ProofImage.Length > 5 * 1024 * 1024)
                        {
                            ModelState.AddModelError("ProofImage", "File size cannot exceed 5MB");
                            return View(model);
                        }

                        ecoAction.ProofImagePath = await SaveFile(model.ProofImage, "proofs");
                    }

                    // Handle receipt upload - use model.Receipt
                    if (model.Receipt != null && model.Receipt.Length > 0)
                    {
                        // Validate file
                        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".pdf" };
                        var fileExtension = Path.GetExtension(model.Receipt.FileName).ToLowerInvariant();

                        if (!allowedExtensions.Contains(fileExtension))
                        {
                            ModelState.AddModelError("Receipt", "Only image and PDF files are allowed");
                            return View(model);
                        }

                        // Check file size (max 5MB)
                        if (model.Receipt.Length > 5 * 1024 * 1024)
                        {
                            ModelState.AddModelError("Receipt", "File size cannot exceed 5MB");
                            return View(model);
                        }

                        ecoAction.ReceiptPath = await SaveFile(model.Receipt, "receipts");
                    }

                    _context.EcoActions.Add(ecoAction);
                    await _context.SaveChangesAsync();

                    LogAudit("EcoAction Created", $"New eco-action submitted: {ecoAction.Title}", "EcoAction", ecoAction.Id);

                    TempData["SuccessMessage"] = "Eco action submitted successfully! It is now pending review.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    // Log the error
                    Console.WriteLine($"Error creating eco action: {ex.Message}");
                    ModelState.AddModelError("", "An error occurred while submitting your eco action. Please try again.");
                }
            }
            else
            {
                // Debug: See what validation errors exist
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var error in errors)
                {
                    Console.WriteLine($"Validation Error: {error.ErrorMessage}");
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        // Update SaveFile method to handle errors better
        private async Task<string> SaveFile(IFormFile file, string folder)
        {
            try
            {
                var webRootPath = _environment.WebRootPath;
                if (string.IsNullOrEmpty(webRootPath))
                {
                    webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                }

                var uploadsFolder = Path.Combine(webRootPath, "uploads", folder);

                // Ensure directory exists
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Generate a safe filename
                var safeFileName = Path.GetFileNameWithoutExtension(file.FileName)
                    .Replace(" ", "-")
                    .Replace("_", "-");

                // Remove any non-alphanumeric characters except dash
                safeFileName = System.Text.RegularExpressions.Regex.Replace(safeFileName, @"[^a-zA-Z0-9\-]", "");

                var extension = Path.GetExtension(file.FileName);
                var uniqueFileName = $"{safeFileName}_{Guid.NewGuid().ToString().Substring(0, 8)}{extension}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                return $"/uploads/{folder}/{uniqueFileName}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving file: {ex.Message}");
                throw; // Re-throw to handle in calling method
            }
        }

        // GET: EcoActions/Review/5 (Admin review)
        public async Task<IActionResult> Review(int? id)
        {
            if (!IsAdmin() || id == null)
                return RedirectToAction("AccessDenied", "Account");

            var ecoAction = await _context.EcoActions
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ecoAction == null)
                return NotFound();

            return View(ecoAction);
        }

        // POST: EcoActions/Approve/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id, string notes = "")
        {
            if (!IsAdmin())
                return RedirectToAction("AccessDenied", "Account");

            var ecoAction = await _context.EcoActions.FindAsync(id);
            if (ecoAction == null)
                return NotFound();

            var oldStatus = ecoAction.Status;
            ecoAction.Status = 2; // Approved
            ecoAction.ReviewedAt = DateTime.Now;
            ecoAction.ReviewedByAdminId = CurrentUserId;
            ecoAction.RejectionReason = notes;

            // Create point transaction
            var transaction = new PointTransaction
            {
                UserId = ecoAction.UserId,
                TransactionType = 1, // EcoAction
                Points = ecoAction.PointsAwarded ?? 0,
                EcoActionId = ecoAction.Id,
                Description = $"Points awarded for eco-action: {ecoAction.Title}",
                TransactionDate = DateTime.Now,
                AdminId = CurrentUserId
            };

            _context.PointTransactions.Add(transaction);
            await _context.SaveChangesAsync();

            LogAudit("EcoAction Approved", $"Eco-action approved: {ecoAction.Title}", "EcoAction", ecoAction.Id, oldStatus.ToString(), "2");

            return RedirectToAction(nameof(AdminIndex));
        }

        // POST: EcoActions/Reject/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string rejectionReason)
        {
            if (!IsAdmin())
                return RedirectToAction("AccessDenied", "Account");

            var ecoAction = await _context.EcoActions.FindAsync(id);
            if (ecoAction == null)
                return NotFound();

            var oldStatus = ecoAction.Status;
            ecoAction.Status = 3; // Rejected
            ecoAction.ReviewedAt = DateTime.Now;
            ecoAction.ReviewedByAdminId = CurrentUserId;
            ecoAction.RejectionReason = rejectionReason;

            _context.Update(ecoAction);
            await _context.SaveChangesAsync();

            LogAudit("EcoAction Rejected", $"Eco-action rejected: {ecoAction.Title}", "EcoAction", ecoAction.Id, oldStatus.ToString(), "3");

            return RedirectToAction(nameof(AdminIndex));
        }

    }
}