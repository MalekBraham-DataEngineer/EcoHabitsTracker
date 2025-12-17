using System.Security.Cryptography;
using System.Text;
using EcoTracker.Models;
using EcoTracker.ViewModels;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoTracker.Controllers
{
    public class AccountController : BaseController
    {
        public AccountController(EcohabitsContext context) : base(context) { }

        // GET: Account/Register
        public IActionResult Register()
        {
            return View(new UserViewModel());
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(UserViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Check if email already exists
            if (await _context.Users.AnyAsync(u => u.Email == model.Email))
            {
                ModelState.AddModelError(nameof(model.Email), "Email already registered");
                return View(model);
            }

            // Hash password using PBKDF2 (secure)
            var passwordHash = HashPassword(model.Password);

            var newUser = new User
            {
                Email = model.Email,
                PasswordHash = passwordHash,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Role = (sbyte)model.Role,
                Phone = model.Phone,
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            LogAudit("User Registration", $"New user registered: {model.Email}", "User", newUser.Id);

            // Auto login
            HttpContext.Session.SetInt32("UserId", newUser.Id);
            HttpContext.Session.SetString("UserRole", newUser.Role.ToString());
            HttpContext.Session.SetString("UserName", $"{newUser.FirstName} {newUser.LastName}");

            return RedirectToAction("Index", "Dashboard");
        }

        private string HashPassword(string password)
        {
            // Generate a 128-bit salt
            byte[] salt = new byte[128 / 8];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            // Hash the password
            string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 256 / 8));

            // Return salt and hash combined
            return $"{Convert.ToBase64String(salt)}:{hashed}";
        }

        

        // GET: Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Email and password are required");
                return View();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.IsActive == true);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid email or password");
                return View();
            }

            // Handle null or empty PasswordHash
            if (string.IsNullOrEmpty(user.PasswordHash) || !VerifyPassword(password, user.PasswordHash))
            {
                ModelState.AddModelError("", "Invalid email or password");
                return View();
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserRole", user.Role.ToString());
            HttpContext.Session.SetString("UserName", $"{user.FirstName} {user.LastName}");

            LogAudit("User Login", $"User logged in: {email}", "User", user.Id);

            return RedirectToAction("Index", "Dashboard");
        }

        // Update VerifyPassword method
        private bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash) || !storedHash.Contains(':'))
                return false;

            var parts = storedHash.Split(':');
            if (parts.Length != 2)
                return false;

            try
            {
                var salt = Convert.FromBase64String(parts[0]);
                var hash = parts[1];

                var newHash = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                    password: password,
                    salt: salt,
                    prf: KeyDerivationPrf.HMACSHA256,
                    iterationCount: 10000,
                    numBytesRequested: 256 / 8));

                return hash == newHash;
            }
            catch
            {
                return false;
            }
        }

        // GET: Account/Logout
        public IActionResult Logout()
        {
            if (CurrentUserId.HasValue)
            {
                LogAudit("User Logout", $"User logged out", "User", CurrentUserId.Value);
            }

            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // GET: Account/Profile
        public async Task<IActionResult> Profile()
        {
            if (!CurrentUserId.HasValue)
                return RedirectToAction("Login");

            var user = await _context.Users.FindAsync(CurrentUserId.Value);
            if (user == null)
                return NotFound();

            // Calculate total points
            var totalPoints = await _context.PointTransactions
                .Where(pt => pt.UserId == CurrentUserId.Value)
                .SumAsync(pt => pt.Points);

            ViewBag.TotalPoints = totalPoints;
            return View(user);
        }
    }
}