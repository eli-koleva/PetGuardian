using PetGuardian.Data;
using PetGuardian.Services.Models.Owners;
using PetGuardian.Services.Models.Pets;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetGuardian.Services.Services
{
    public class PUserService
    {
        private readonly PetDbContext _context;

        public PUserService(PetDbContext context)
        {
            _context = context;
        }

        //public async Task<IReadOnlyCollection<PUserListItemDto>> GetAllAsync()
        //{
        //    var pets = await _context.Pets
        //        .AsNoTracking()
        //        .OrderBy(p => p.Id)
        //        .Include(p => p.Owner)
        //        .Select(p => new PetListItemDto
        //        {
        //            Id = p.Id,
        //            Name = p.Name,
        //            Species = p.Species,
        //            Breed = p.Breed,
        //            BirthDate = p.BirthDate,
        //            Weight = p.Weight,
        //            OwnerName = $"{p.Owner.FirstName} {p.Owner.LastName}",
        //        })
        //        .ToListAsync();

        //    return pets;
        //}
        public async Task<IReadOnlyCollection<PetListItemDto>> GetAllAsync()
        {
            return await _context.Pets
                .AsNoTracking()
                .OrderBy(p => p.Id)
                .Select(p => new PetListItemDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Species = p.Species,
                    Breed = p.Breed,
                    BirthDate = p.BirthDate,
                    Weight = p.Weight,
                    OwnerName = p.Owner.FirstName + " " + p.Owner.LastName
                })
                .ToListAsync();
        }

    }
}
