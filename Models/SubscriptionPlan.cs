using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fitness_manager.Models
{
    public class SubscriptionPlan
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        /// <summary>Тривалість у днях</summary>
        public int DurationDays { get; set; }

        public decimal Price { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        // Nav
        public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    }
}
