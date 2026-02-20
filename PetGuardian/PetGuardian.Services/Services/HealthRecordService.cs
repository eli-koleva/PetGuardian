using PetGuardian.Data;
using PetGuardian.Services.Models.HealthRecords;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PetGuardian.Data.Entities;
using PetGuardian.Services.Models.CareReminders;
using PetGuardian.Services.Contracts;

namespace PetGuardian.Services.Services
{
    public class HealthRecordService :IHealthRecord
    {
        private readonly PetDbContext _context;
        public HealthRecordService(PetDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyCollection<HealthRecordListItemDto>> GetAllAsync()
        {
            var healthRecords = await _context.HealthRecords
                .AsNoTracking()
                .OrderBy(r => r.Id)
                .Include(r => r.PetId)
                .Select(r => new HealthRecordListItemDto
                {
                    Id = r.Id,
                    VetVisitDate = r.VetVisitDate,
                    Diagnosis = r.Diagnosis,
                    Treatment = r.Treatment,
                    PetId = r.PetId,
                })
                .ToListAsync();

            return healthRecords;
        }
        public async Task CreateAsync(HealthRecordCreateDto dto)
        {
            var entity = new HealthRecord
            {
                Id = dto.Id,
                VetVisitDate = dto.VetVisitDate,
                Diagnosis = dto.Diagnosis,
                Treatment = dto.Treatment,
                PetId = dto.PetId,
            };

            _context.HealthRecords.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(HealthRecordEditDto dto)
        {
            var entity = await _context.HealthRecords.FirstOrDefaultAsync(p => p.Id == dto.Id);
            if (entity is null) return false;

            entity.Id = dto.Id;
            entity.VetVisitDate = dto.VetVisitDate;
            entity.Diagnosis = dto.Diagnosis;
            entity.Treatment = dto.Treatment;
            entity.PetId = dto.PetId;

            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<HealthRecordDeleteDto?> GetForDeleteAsync(int id)
        {
            return await _context.HealthRecords
                .AsNoTracking()
                .Where(r => r.Id == id)
                .Select(r => new HealthRecordDeleteDto
                {
                    Id = r.Id,
                    VetVisitDate = r.VetVisitDate,
                    Diagnosis = r.Diagnosis,
                    Treatment = r.Treatment,
                    PetId = r.PetId,
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.HealthRecords.FirstOrDefaultAsync(r => r.Id == id);
            if (entity is null) return false;

            _context.HealthRecords.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
