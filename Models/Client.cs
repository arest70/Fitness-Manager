using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace fitness_manager.Models
{
    // ─── Client ─────────────────────────────────────
    public class Client
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(200)]
        public string? Email { get; set; }

        public DateTime JoinDate { get; set; } = DateTime.Today;

        // Відносний шлях до фото (Assets/ClientPhotos/...)
        [MaxLength(500)]
        public string? PhotoPath { get; set; }

        // Nav
        public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();

        // Computed
        public string FullName => $"{FirstName} {LastName}";
    }
}