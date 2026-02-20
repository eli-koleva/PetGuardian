using PetGuardian.Services.Models.HealthRecords;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetGuardian.Services.Contracts
{
    public interface IHealthRecord
    {
        Task<IReadOnlyCollection<HealthRecordListItemDto>> GetAllAsync();
        Task CreateAsync(HealthRecordCreateDto dto);
        Task<bool> UpdateAsync(HealthRecordEditDto dto);
        Task<HealthRecordDeleteDto?> GetForDeleteAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}
