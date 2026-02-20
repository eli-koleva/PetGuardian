using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetGuardian.Services.Contracts;
using PetGuardian.Services.Models.Pets;
using PetGuardian.Web.ViewModels.Pets;

namespace PetGuardian.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PetsController : Controller
    {
        private readonly IPetService _pets;

        public PetsController(IPetService pets)
        {
            _pets = pets;
        }

        // GET: /Admin/Pets
        public async Task<IActionResult> Index()
        {
            var model = await _pets.GetAllAsync(); // returns PetListItemDto list
            return View(model);
        }

        // GET: /Admin/Pets/Create
        public IActionResult Create()
        {
            return View(new PetCreateViewModel());
        }

        // POST: /Admin/Pets/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PetCreateViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var dto = new PetCreateDto
            {
                Name = vm.Name,
                Species = vm.Species,
                Breed = vm.Breed,
                BirthDate = vm.BirthDate,
                Weight = vm.Weight,
                OwnerId = vm.OwnerId
            };

            await _pets.CreateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Pets/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            // Your service doesn't have GetForEditAsync, so we reuse GetAllAsync
            var pet = (await _pets.GetAllAsync()).FirstOrDefault(p => p.Id == id);
            if (pet is null) return NotFound();

            var vm = new PetEditViewModel
            {
                Id = pet.Id,
                Name = pet.Name,
                Species = pet.Species,
                Breed = pet.Breed,
                BirthDate = pet.BirthDate,
                Weight = pet.Weight,
                // OwnerId not available in PetListItemDto; keep it in the form if you want,
                // but you'll need service support to load it.
            };

            return View(vm);
        }

        // POST: /Admin/Pets/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PetEditViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var dto = new PetEditDto
            {
                Id = vm.Id,
                Name = vm.Name,
                Species = vm.Species,
                Breed = vm.Breed,
                BirthDate = vm.BirthDate,
                Weight = vm.Weight
                // OwnerId is not updated in your service UpdateAsync anyway
            };

            var updated = await _pets.UpdateAsync(dto);
            if (!updated) return NotFound();

            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Pets/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var model = await _pets.GetForDeleteAsync(id);
            if (model is null) return NotFound();

            return View(model); // view can use PetDeleteDto directly
        }

        // POST: /Admin/Pets/DeleteConfirmed/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleted = await _pets.DeleteAsync(id);
            if (!deleted)
            {
                TempData["Error"] = "Cannot delete this pet.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Message"] = "Pet deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
