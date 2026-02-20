using PetGuardian.Services.Models.CareReminders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetGuardian.Services.Contracts
{
    public interface ICareReminder
    {
        Task<IReadOnlyCollection<CareReminderListItemDto>> GetAllAsync();
        Task CreateAsync(CareReminderCreateDto dto);
        Task<bool> UpdateAsync(CareReminderEditDto dto);
        Task<CareReminderDeleteDto?> GetForDeleteAsync(int id);
        Task<bool> DeleteAsync(int id);

    }
}
