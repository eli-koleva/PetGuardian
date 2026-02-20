using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetGuardian.Web.ViewModels.HealthRecords
{
    public class HealthRecordEditViewModel
    {
        public int Id { get; set; }
        public DateOnly VetVisitDate { get; set; }
        public string Diagnosis { get; set; } = string.Empty;
        public string Treatment { get; set; } = string.Empty;
        public string PetName { get; set; } = null!;
        public int PetId { get; set; } 
    }

}
