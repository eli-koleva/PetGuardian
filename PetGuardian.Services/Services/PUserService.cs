using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PetGuardian.Data;
using PetGuardian.Data.Entities;
using PetGuardian.Services.Contracts;
using PetGuardian.Services.Models.AdminUsers;
using PetGuardian.Services.Models.Pets;
using PetGuardian.Services.Models.User;

namespace PetGuardian.Services.Services
{
    public class PUserService : IPUserService
    {
        private readonly PetDbContext _context;
        private readonly UserManager<PUser> _userManager;

        public PUserService(PetDbContext context, UserManager<PUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IReadOnlyCollection<PetDropDownDto>> GetPetsAsync(string ownerId)
        {
            return await _context.Pets
                .AsNoTracking()
                .Where(p => p.OwnerId == ownerId)
                .OrderBy(p => p.Name)
                .Select(p => new PetDropDownDto { Id = p.Id, Name = p.Name })
                .ToListAsync();
        }

        public async Task<IReadOnlyCollection<PetGuardian.Services.Models.AdminUsers.UserListItemDto>> GetAllUsersAsync()
        {
            var users = await _userManager.Users
                .AsNoTracking()
                .OrderBy(u => u.Email)
                .ToListAsync();

            var result = new List<PetGuardian.Services.Models.AdminUsers.UserListItemDto>();

            foreach (var u in users)
            {
                var petIds = await _context.Pets.AsNoTracking()
                    .Where(p => p.OwnerId == u.Id)
                    .Select(p => p.Id)
                    .ToListAsync();

                var petsCount = petIds.Count;
                var remindersCount = petIds.Count == 0 ? 0 :
                    await _context.CareReminders.AsNoTracking().CountAsync(r => petIds.Contains(r.PetId));
                var recordsCount = petIds.Count == 0 ? 0 :
                    await _context.HealthRecords.AsNoTracking().CountAsync(r => petIds.Contains(r.PetId));

                var roles = await _userManager.GetRolesAsync(u);

                result.Add(new PetGuardian.Services.Models.AdminUsers.UserListItemDto
                {
                    Id = u.Id,
                    Email = u.Email ?? "",
                    FirstName = u.FirstName ?? "",
                    LastName = u.LastName ?? "",
                    PetsCount = petsCount,
                    CareRemindersCount = remindersCount,
                    HealthRecordsCount = recordsCount,
                    Roles = roles.ToList() 
                });
            }

            return result;
        }


        public async Task<bool> UserExistsByIdAsync(string userId)
            => await _userManager.Users.AsNoTracking().AnyAsync(u => u.Id == userId);

        public async Task<DeleteUserResultDto> DeleteUserAsync(string userId, string currentAdminId)
        {
            if (userId == currentAdminId)
                return new DeleteUserResultDto(false, "You can’t delete yourself.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return new DeleteUserResultDto(false, "User not found.");

            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Contains("Admin"))
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                if (admins.Count <= 1)
                    return new DeleteUserResultDto(false, "You can’t delete the last Admin account.");
            }

            using var tx = await _context.Database.BeginTransactionAsync();

            var petIds = await _context.Pets
                .Where(p => p.OwnerId == userId)
                .Select(p => p.Id)
                .ToListAsync();

            if (petIds.Count > 0)
            {
                var reminders = await _context.CareReminders.Where(r => petIds.Contains(r.PetId)).ToListAsync();
                _context.CareReminders.RemoveRange(reminders);

                var records = await _context.HealthRecords.Where(r => petIds.Contains(r.PetId)).ToListAsync();
                _context.HealthRecords.RemoveRange(records);

                var pets = await _context.Pets.Where(p => p.OwnerId == userId).ToListAsync();
                _context.Pets.RemoveRange(pets);

                await _context.SaveChangesAsync();
            }

            var identityResult = await _userManager.DeleteAsync(user);
            if (!identityResult.Succeeded)
            {
                await tx.RollbackAsync();
                return new DeleteUserResultDto(false, string.Join("; ", identityResult.Errors.Select(e => e.Description)));
            }

            await tx.CommitAsync();
            return new DeleteUserResultDto(true, "User deleted successfully.");
        }
    }
}
