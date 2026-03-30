using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fitness_manager.Models
{
        public class Trainer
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

            public int? SpecialtyId { get; set; }
            public TrainerSpecialty? Specialty { get; set; }

            // Відносний шлях до фото (Assets/TrainerPhotos/...)
            [MaxLength(500)]
            public string? PhotoPath { get; set; }

            // Nav
            public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();

            // Computed
            public string FullName => $"{FirstName} {LastName}";
        }
}
