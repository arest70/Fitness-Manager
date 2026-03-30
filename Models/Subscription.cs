using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fitness_manager.Models
{
    public class Subscription
    {
        public int Id { get; set; }

        public int ClientId { get; set; }
        public Client? Client { get; set; }

        public int? TrainerId { get; set; }
        public Trainer? Trainer { get; set; }

        public int PlanId { get; set; }
        public SubscriptionPlan? Plan { get; set; }

        public DateTime StartDate { get; set; } = DateTime.Today;
        public DateTime EndDate { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        // Computed
        public bool IsActive => EndDate >= DateTime.Today;
        public int DaysLeft => (EndDate - DateTime.Today).Days;
        public bool IsExpiringSoon => IsActive && DaysLeft <= 7;

        public string StatusText => IsActive
            ? (IsExpiringSoon ? $"⚠ Закінчується ({DaysLeft} дн.)" : $"✓ Активний ({DaysLeft} дн.)")
            : "✗ Закінчився";
    }
}
