using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetGuardian.Data.Entities
{
    public class HealthRecord
    {
        [Key]
        public int Id { get; set; }
        public DateOnly VetVisitDate { get; set; }
        public string Diagnosis { get; set; } = string.Empty;
        public string Treatment { get; set; } = string.Empty;
        public int PetId { get; set; }
        public Pet Pet { get; set; }
    }
}