using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fitness_manager.Models
{
    public class Achievement
    {
        public int Id { get; set; }

        public int? ClientId { get; set; }
        public Client? Client { get; set; }

        public int? TrainerId { get; set; }     
        public Trainer? Trainer { get; set; }    

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        public DateTime Date { get; set; } = DateTime.Today;

        [MaxLength(1000)]
        public string? MediaPath { get; set; }

        public bool IsUrl => MediaPath?.StartsWith("http", StringComparison.OrdinalIgnoreCase) == true;
    }
}
