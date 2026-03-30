using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using fitness_manager.Data;
using fitness_manager.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace fitness_manager.Services
{
    public class AchievementService
    {
        private readonly AppDbContext _db;
        public AchievementService(AppDbContext db) => _db = db;

        public async Task<List<Achievement>> GetAllAsync() =>
            await _db.Achievements
                     .Include(a => a.Client)
                     .OrderByDescending(a => a.Date)
                     .ToListAsync();

        public async Task<Achievement?> GetByIdAsync(int id) =>
            await _db.Achievements.Include(a => a.Client).FirstOrDefaultAsync(a => a.Id == id);

        public async Task AddAsync(Achievement a)
        {
            _db.Achievements.Add(a);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Achievement a)
        {
            _db.Achievements.Update(a);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var a = await _db.Achievements.FindAsync(id);
            if (a != null) { _db.Achievements.Remove(a); await _db.SaveChangesAsync(); }
        }
    }

    // ═══════════════════════════════════════════════
    // StatisticsService
    // ═══════════════════════════════════════════════
    public class StatRow
    {
        public string Metric { get; set; } = "";
        public string Value { get; set; } = "";
        public string Note { get; set; } = "";
    }

    public class StatisticsService
    {
        private readonly AppDbContext _db;
        public StatisticsService(AppDbContext db) => _db = db;

        public async Task<List<StatRow>> GetStatsAsync()
        {
            var today = DateTime.Today;
            var rows = new List<StatRow>();

            var clientCount = await _db.Clients.CountAsync();
            var trainerCount = await _db.Trainers.CountAsync();
            var totalSubs = await _db.Subscriptions.CountAsync();
            var activeSubs = await _db.Subscriptions.CountAsync(s => s.EndDate >= today);
            var specCount = await _db.TrainerSpecialties.CountAsync();
            var planCount = await _db.SubscriptionPlans.CountAsync();

            rows.Add(new StatRow { Metric = "Клієнтів", Value = clientCount.ToString(), Note = "загалом у системі" });
            rows.Add(new StatRow { Metric = "Тренерів", Value = trainerCount.ToString(), Note = "зареєстровано" });
            rows.Add(new StatRow { Metric = "Абонементів", Value = totalSubs.ToString(), Note = "всього" });
            rows.Add(new StatRow { Metric = "Активних абон.", Value = activeSubs.ToString(), Note = "діючих зараз" });
            rows.Add(new StatRow { Metric = "Спеціалізацій", Value = specCount.ToString(), Note = "видів тренувань" });
            rows.Add(new StatRow { Metric = "Планів/цін", Value = planCount.ToString(), Note = "варіантів абонементів" });

            // Найпопулярніший план
            var topPlan = await _db.Subscriptions
                .Include(s => s.Plan)
                .GroupBy(s => s.Plan!.Name)
                .OrderByDescending(g => g.Count())
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .FirstOrDefaultAsync();

            if (topPlan != null)
                rows.Add(new StatRow { Metric = "Топ план", Value = topPlan.Name, Note = $"{topPlan.Count} оформлень" });

            // Найпопулярніша спеціалізація
            var topSpec = await _db.Trainers
                .Include(t => t.Specialty)
                .Where(t => t.Specialty != null)
                .GroupBy(t => t.Specialty!.Name)
                .OrderByDescending(g => g.Count())
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .FirstOrDefaultAsync();

            if (topSpec != null)
                rows.Add(new StatRow { Metric = "Топ спеціалізація", Value = topSpec.Name, Note = $"{topSpec.Count} тренерів" });

            return rows;
        }
    }
}
