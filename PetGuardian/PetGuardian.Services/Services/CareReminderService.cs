using Microsoft.EntityFrameworkCore;
using PetGuardian.Data;
using PetGuardian.Data.Entities;
using PetGuardian.Services.Contracts;
using PetGuardian.Services.Models.CareReminders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetGuardian.Services.Services
{
    public class CareReminderService :ICareReminder
    {
        private readonly PetDbContext _context;
        public CareReminderService(PetDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyCollection<CareReminderListItemDto>> GetAllAsync()
        {
            var careReminders = await _context.CareReminders
                .AsNoTracking()
                .OrderBy(r => r.Id)
                .Include(r => r.PetId)
                .Select(r => new CareReminderListItemDto
                {
                    Id = r.Id,
                    ReminderType = r.ReminderType,
                    NextDueDate = r.NextDueDate,
                    PetId = r.PetId,
                })
                .ToListAsync();

            return careReminders;
        }



        public async Task CreateAsync(CareReminderCreateDto dto)
        {
            var entity = new CareReminder
            {
                    Id = dto.Id,
                    ReminderType = dto.ReminderType,
                    NextDueDate = dto.NextDueDate,
                    PetId = dto.PetId,
            };

            _context.CareReminders.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(CareReminderEditDto dto)
        {
            var entity = await _context.CareReminders.FirstOrDefaultAsync(p => p.Id == dto.Id);
            if (entity is null) return false;

            entity.Id = dto.Id;
            entity.ReminderType = dto.ReminderType;
            entity.NextDueDate = dto.NextDueDate;
            entity.PetId = dto.PetId;

            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<CareReminderDeleteDto?> GetForDeleteAsync(int id)
        {
            return await _context.CareReminders
                .AsNoTracking()
                .Where(r => r.Id == id)
                .Select(r => new CareReminderDeleteDto
                {
                    Id = r.Id,
                    ReminderType = r.ReminderType,
                    NextDueDate = r.NextDueDate,
                    PetId = r.PetId,
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.CareReminders.FirstOrDefaultAsync(r => r.Id == id);
            if (entity is null) return false;

            _context.CareReminders.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
