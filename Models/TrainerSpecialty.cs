using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fitness_manager.Models
{
        public class TrainerSpecialty
        {
            public int Id { get; set; }

            [Required, MaxLength(150)]
            public string Name { get; set; } = string.Empty;

            [MaxLength(500)]
            public string? Description { get; set; }

            // Nav
            public ICollection<Trainer> Trainers { get; set; } = new List<Trainer>();
        }
}
