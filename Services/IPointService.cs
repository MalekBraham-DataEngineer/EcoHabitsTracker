using EcoTracker.Models;

namespace EcoTracker.Services
{
    public interface IPointService
    {
        Task<int> CalculateUserPointsAsync(int userId);
        Task AwardPointsForEcoActionAsync(int userId, int ecoActionId, int points, int? adminId = null);
        Task<bool> DeductPointsForRedemptionAsync(int userId, int rewardId, int points);
        Task<int> GetAvailablePointsAsync(int userId);
        Task<List<PointTransaction>> GetUserPointHistoryAsync(int userId, DateTime? fromDate = null, DateTime? toDate = null);
    }
}