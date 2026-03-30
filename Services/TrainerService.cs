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
    public class TrainerService
    {
        private readonly AppDbContext _db;
        public TrainerService(AppDbContext db) => _db = db;

        public async Task<List<Trainer>> GetAllAsync() =>
            await _db.Trainers
                     .Include(t => t.Specialty)
                     .OrderBy(t => t.LastName)
                     .ToListAsync();

        public async Task<Trainer?> GetByIdAsync(int id) =>
            await _db.Trainers.Include(t => t.Specialty).FirstOrDefaultAsync(t => t.Id == id);

        public async Task AddAsync(Trainer t)
        {
            _db.Trainers.Add(t);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Trainer t)
        {
            _db.Trainers.Update(t);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var t = await _db.Trainers
                .Include(t => t.Subscriptions)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (t == null) return;

            // Відв'язати тренера від підписок (замість видалення)
            foreach (var s in t.Subscriptions)
                s.TrainerId = null;

            _db.Trainers.Remove(t);
            await _db.SaveChangesAsync();
        }

        // Топ тренерів за кількістю активних клієнтів
        public async Task<List<(Trainer Trainer, int ClientCount)>> GetTopByClientsAsync(int top = 10)
        {
            var today = DateTime.Today;

            var result = await _db.Subscriptions
                .Where(s => s.EndDate >= today && s.TrainerId != null)
                .GroupBy(s => s.TrainerId)
                .Select(g => new { TrainerId = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(top)
                .ToListAsync();

            var trainerIds = result.Select(x => x.TrainerId).ToList();

            var trainers = await _db.Trainers
                .Include(t => t.Specialty)        // ← підвантажити спеціальність
                .Where(t => trainerIds.Contains(t.Id))
                .ToListAsync();

            return result
                .Select(x => (
                    Trainer: trainers.First(t => t.Id == x.TrainerId),
                    ClientCount: x.Count
                ))
                .ToList();
        }

        public async Task<List<TrainerSpecialty>> GetSpecialtiesAsync() =>
            await _db.TrainerSpecialties.OrderBy(s => s.Name).ToListAsync();

        public async Task AddSpecialtyAsync(TrainerSpecialty s)
        {
            _db.TrainerSpecialties.Add(s);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateSpecialtyAsync(TrainerSpecialty s)
        {
            _db.TrainerSpecialties.Update(s);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteSpecialtyAsync(int id)
        {
            var s = await _db.TrainerSpecialties.FindAsync(id);
            if (s != null) { _db.TrainerSpecialties.Remove(s); await _db.SaveChangesAsync(); }
        }
    }
}