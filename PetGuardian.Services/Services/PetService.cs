using Microsoft.EntityFrameworkCore;
using PetGuardian.Data;
using PetGuardian.Data.Entities;
using PetGuardian.Services.Contracts;
using PetGuardian.Services.Models.Pets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetGuardian.Services.Services
{
    public class PetService :IPetService
    {
        private readonly PetDbContext _context;

        public PetService(PetDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyCollection<PetListItemDto>> GetAllAsync()
        {
            var pets = await _context.Pets
                .AsNoTracking()
                .OrderBy(p => p.Id)
                .Include(p => p.Owner)
                .Select(p => new PetListItemDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Species = p.Species,
                    Breed = p.Breed,
                    BirthDate = p.BirthDate,
                    Weight = p.Weight,
                    OwnerName = $"{p.Owner.FirstName} {p.Owner.LastName}",
                })
                .ToListAsync();

            return pets;
        }

        public async Task<IReadOnlyCollection<PetListItemDto>> GetAllByUserAsync(string userId)
        {
            var pets = await _context.Pets
                .AsNoTracking()
                .OrderBy(p => p.Id)
                .Include(p => p.Owner)
                .Where(p => p.OwnerId == userId)
                .Select(p => new PetListItemDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Species = p.Species,
                    Breed = p.Breed,
                    BirthDate = p.BirthDate,
                    Weight = p.Weight,
                    OwnerName = $"{p.Owner.FirstName} {p.Owner.LastName}",
                })
                .ToListAsync();

            return pets;
        }

        public async Task CreateAsync(PetCreateDto dto)
        {
            var entity = new Pet
            {
                Id = dto.Id,
                Name = dto.Name,
                Species = dto.Species,
                Breed = dto.Breed,
                BirthDate = dto.BirthDate,
                Weight = dto.Weight,
                OwnerId = dto.OwnerId.ToString(),
            };

            _context.Pets.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(PetEditDto dto)
        {
            var entity = await _context.Pets.FirstOrDefaultAsync(p => p.Id == dto.Id);
            if (entity is null) return false;

            entity.Id = dto.Id;
            entity.Name = dto.Name;
            entity.Species = dto.Species;
            entity.Breed = dto.Breed;
            entity.BirthDate = dto.BirthDate;
            entity.Weight = dto.Weight;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PetDeleteDto?> GetForDeleteAsync(int id)
        {
            return await _context.Pets
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new PetDeleteDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Species = p.Species,
                    Breed = p.Breed,
                    BirthDate = p.BirthDate,
                    Weight = p.Weight,
                   // OwnerId = p.OwnerId.,
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Pets.FirstOrDefaultAsync(p => p.Id == id);
            if (entity is null) return false;

            //var hasOrders = await _context.Orders.AnyAsync(o => o.ProductId == id);
            //if (hasOrders) return false; // защитен delete

            _context.Pets.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
