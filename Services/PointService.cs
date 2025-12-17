using Microsoft.EntityFrameworkCore;
using EcoTracker.Models;

namespace EcoTracker.Services
{
    public class PointService : IPointService
    {
        private readonly EcohabitsContext _context;
        private readonly ILogger<PointService> _logger;

        public PointService(EcohabitsContext context, ILogger<PointService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<int> CalculateUserPointsAsync(int userId)
        {
            try
            {
                return await _context.PointTransactions
                    .Where(pt => pt.UserId == userId)
                    .SumAsync(pt => pt.Points);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating points for user {UserId}", userId);
                return 0;
            }
        }

        public async Task AwardPointsForEcoActionAsync(int userId, int ecoActionId, int points, int? adminId = null)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var ecoAction = await _context.EcoActions.FindAsync(ecoActionId);
                if (ecoAction == null)
                    throw new ArgumentException($"EcoAction with ID {ecoActionId} not found");

                var transactionRecord = new PointTransaction
                {
                    UserId = userId,
                    TransactionType = 1, // EcoAction
                    Points = points,
                    EcoActionId = ecoActionId,
                    Description = $"Points awarded for eco-action: {ecoAction.Title}",
                    TransactionDate = DateTime.Now,
                    AdminId = adminId
                };

                _context.PointTransactions.Add(transactionRecord);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error awarding points for eco-action {EcoActionId}", ecoActionId);
                throw;
            }
        }

        public async Task<bool> DeductPointsForRedemptionAsync(int userId, int rewardId, int points)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var availablePoints = await CalculateUserPointsAsync(userId);
                if (availablePoints < points)
                    return false;

                var reward = await _context.Rewards.FindAsync(rewardId);
                if (reward == null)
                    throw new ArgumentException($"Reward with ID {rewardId} not found");

                var transactionRecord = new PointTransaction
                {
                    UserId = userId,
                    TransactionType = 2, // RewardRedemption
                    Points = -points,
                    Description = $"Points deducted for reward: {reward.Title}",
                    TransactionDate = DateTime.Now
                };

                _context.PointTransactions.Add(transactionRecord);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error deducting points for redemption");
                return false;
            }
        }

        public async Task<int> GetAvailablePointsAsync(int userId)
        {
            return await CalculateUserPointsAsync(userId);
        }

        public async Task<List<PointTransaction>> GetUserPointHistoryAsync(int userId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _context.PointTransactions
                .Include(pt => pt.EcoAction)
                .Include(pt => pt.Redemption)
                .Include(pt => pt.Redemption!.Reward)
                .Where(pt => pt.UserId == userId);

            if (fromDate.HasValue)
                query = query.Where(pt => pt.TransactionDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(pt => pt.TransactionDate <= toDate.Value.AddDays(1));

            return await query.ToListAsync();
        }
    }
}