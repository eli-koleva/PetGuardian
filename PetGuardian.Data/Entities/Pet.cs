using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetGuardian.Data.Entities
{
    public class Pet
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty;
        public string Breed { get; set; } = string.Empty;
        public DateOnly BirthDate { get; set; }
        public double Weight { get; set; }
        public string OwnerId { get; set; } = null!;
        public PUser Owner { get; set; } = null!;
        public ICollection<CareReminder> CareReminders { get; set; } = new List<CareReminder>();
        public ICollection<HealthRecord> HealthRecords { get; set; } = new List<HealthRecord>();
    }
}
