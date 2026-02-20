using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetGuardian.Web.ViewModels.CareReminders
{
    public class CareReminderListItemViewModel
    {
        public int Id { get; set; }
        public string ReminderType { get; set; } = string.Empty;
        public DateOnly NextDueDate { get; set; }
        public int PetId { get; set; }
    }
}
