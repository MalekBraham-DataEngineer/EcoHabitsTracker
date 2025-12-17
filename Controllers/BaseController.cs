using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcoTracker.Models;
using System.Text.Json;

namespace EcoTracker.Controllers
{
    public class BaseController : Controller
    {
        protected readonly EcohabitsContext _context;

        public BaseController(EcohabitsContext context)
        {
            _context = context;
        }

        // Helper properties with null handling
        public int? CurrentUserId => HttpContext.Session.GetInt32("UserId");

        public string? CurrentUserRole => HttpContext.Session.GetString("UserRole");

        public string? CurrentUserName => HttpContext.Session.GetString("UserName");

        // Helper methods with null checks
        public bool IsAdmin() => CurrentUserRole == "3";
        public bool IsPartner() => CurrentUserRole == "2";
        public bool IsCivilian() => CurrentUserRole == "1";
        public bool IsLoggedIn() => CurrentUserId.HasValue && !string.IsNullOrEmpty(CurrentUserRole);

        protected void LogAudit(string action, string description, string? entityType = null, int? entityId = null, string? oldValues = null, string? newValues = null)
        {
            var auditLog = new AuditLog
            {
                Action = action,
                Description = description,
                UserId = CurrentUserId,
                AdminId = IsAdmin() ? CurrentUserId : null,
                EntityType = entityType,
                EntityId = entityId,
                OldValues = oldValues,
                NewValues = newValues,
                CreatedAt = DateTime.Now,
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
            };

            _context.AuditLogs.Add(auditLog);
        }
    }
}