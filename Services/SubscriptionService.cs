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
    public class SubscriptionService
    {
        private readonly AppDbContext _db;
        public SubscriptionService(AppDbContext db) => _db = db;

        public async Task<List<Subscription>> GetAllAsync() =>
            await _db.Subscriptions
                     .Include(s => s.Client)
                     .Include(s => s.Trainer)
                     .Include(s => s.Plan)
                     .OrderByDescending(s => s.StartDate)
                     .ToListAsync();

        public async Task<Subscription?> GetByIdAsync(int id) =>
            await _db.Subscriptions
                     .Include(s => s.Client)
                     .Include(s => s.Trainer)
                     .Include(s => s.Plan)
                     .FirstOrDefaultAsync(s => s.Id == id);

        public async Task AddAsync(Subscription s)
        {
            _db.Subscriptions.Add(s);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Subscription s)
        {
            _db.Subscriptions.Update(s);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var s = await _db.Subscriptions.FindAsync(id);
            if (s != null) { _db.Subscriptions.Remove(s); await _db.SaveChangesAsync(); }
        }

        // Абонементи що закінчуються < 7 днів
        public async Task<List<Subscription>> GetExpiringSoonAsync()
        {
            var today = DateTime.Today;
            var limit = today.AddDays(7);
            return await _db.Subscriptions
                .Include(s => s.Client)
                .Include(s => s.Trainer)
                .Include(s => s.Plan)
                .Where(s => s.EndDate >= today && s.EndDate <= limit)
                .OrderBy(s => s.EndDate)
                .ToListAsync();
        }

        public async Task<List<SubscriptionPlan>> GetPlansAsync() =>
            await _db.SubscriptionPlans.OrderBy(p => p.Price).ToListAsync();

        public async Task AddPlanAsync(SubscriptionPlan p)
        {
            _db.SubscriptionPlans.Add(p);
            await _db.SaveChangesAsync();
        }

        public async Task UpdatePlanAsync(SubscriptionPlan p)
        {
            _db.SubscriptionPlans.Update(p);
            await _db.SaveChangesAsync();
        }

        public async Task DeletePlanAsync(int id)
        {
            var p = await _db.SubscriptionPlans.FindAsync(id);
            if (p != null) { _db.SubscriptionPlans.Remove(p); await _db.SaveChangesAsync(); }
        }
    }
}