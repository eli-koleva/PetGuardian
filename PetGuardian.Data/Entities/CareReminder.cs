using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace PetGuardian.Data.Entities
{
    public class CareReminder
    {
        [Key]
        public int Id { get; set; }
        public string ReminderType { get; set; } = string.Empty;
        public DateOnly NextDueDate { get; set; }
        public int PetId { get; set; }
        public Pet Pet { get; set; }

    }
}