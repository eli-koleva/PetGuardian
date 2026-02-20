using PetGuardian.Services.Models.Pets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetGuardian.Services.Contracts
{
    public interface IPetService
    {
        Task<IReadOnlyCollection<PetListItemDto>> GetAllAsync();
        Task<IReadOnlyCollection<PetListItemDto>> GetAllByUserAsync(string userId);
        Task CreateAsync(PetCreateDto dto);
        Task<bool> UpdateAsync(PetEditDto dto);
        Task<PetDeleteDto?> GetForDeleteAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}
