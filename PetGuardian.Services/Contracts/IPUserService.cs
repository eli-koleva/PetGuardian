using PetGuardian.Data.Entities;
using PetGuardian.Services.Models.AdminUsers;
using PetGuardian.Services.Models.Pets;
using PetGuardian.Services.Models.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetGuardian.Services.Contracts
{
    public interface IPUserService
    {
        Task<IReadOnlyCollection<PetDropDownDto>> GetPetsAsync(string ownerId);
        Task<IReadOnlyCollection<UserListItemDto>> GetAllUsersAsync();
        Task<bool> UserExistsByIdAsync(string userId);
        Task<DeleteUserResultDto> DeleteUserAsync(string userId, string currentAdminId);
    }
}
