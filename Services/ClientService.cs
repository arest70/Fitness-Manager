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
    public class ClientService
    {
        private readonly AppDbContext _db;
        public ClientService(AppDbContext db) => _db = db;

        public async Task<List<Client>> GetAllAsync() =>
            await _db.Clients.OrderBy(c => c.LastName).ThenBy(c => c.FirstName).ToListAsync();

        public async Task<Client?> GetByIdAsync(int id) =>
            await _db.Clients.FindAsync(id);

        public async Task AddAsync(Client c)
        {
            _db.Clients.Add(c);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Client c)
        {
            _db.Clients.Update(c);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var c = await _db.Clients
                .Include(c => c.Subscriptions)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (c == null) return;

            // Видалити підписки клієнта перед видаленням клієнта
            _db.Subscriptions.RemoveRange(c.Subscriptions);

            _db.Clients.Remove(c);
            await _db.SaveChangesAsync();
        }

        // Найстаріші клієнти (за датою вступу)
        public async Task<List<Client>> GetOldestAsync(int top = 10) =>
            await _db.Clients.OrderBy(c => c.JoinDate).Take(top).ToListAsync();
    }
}