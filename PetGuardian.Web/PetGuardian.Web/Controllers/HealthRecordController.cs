using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PetGuardian.Services.Contracts;
using PetGuardian.Services.Models.HealthRecords;
using PetGuardian.Web.ViewModels.HealthRecords;
using System.Security.Claims;

namespace PetGuardian.Web.Controllers
{
    public class HealthRecordController : Controller
    {
        private readonly IHealthRecord _healthRecords;
        private readonly IPUserService _userService;

        public HealthRecordController(IHealthRecord healthRecords, IPUserService userService)
        {
            _healthRecords = healthRecords;
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(ownerId)) return Challenge();

            var myPets = await _userService.GetPetsAsync(ownerId);

            var petNames = myPets.ToDictionary(p => p.Id, p => p.Name);
            ViewBag.PetNames = petNames;

            var model = await _healthRecords.GetAllAsync();

            var onlyMine = model.Where(r => petNames.ContainsKey(r.PetId)).ToList();

            return View(onlyMine);
        }


        public async Task<IActionResult> Create()
        {
            var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(ownerId)) return Challenge();

            var pets = await _userService.GetPetsAsync(ownerId);
            ViewBag.Pets = new SelectList(pets, "Id", "Name");

            return View(new HealthRecordCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HealthRecordCreateViewModel vm)
        {
            var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(ownerId)) return Challenge();

            var pets = await _userService.GetPetsAsync(ownerId);
            ViewBag.Pets = new SelectList(pets, "Id", "Name", vm.PetId);

            if (!ModelState.IsValid)
                return View(vm);

            if (!pets.Any(p => p.Id == vm.PetId))
            {
                ModelState.AddModelError(nameof(vm.PetId), "Invalid pet selection.");
                return View(vm);
            }

            var dto = new HealthRecordCreateDto
            {
                VetVisitDate = vm.VetVisitDate,
                Diagnosis = vm.Diagnosis,
                Treatment = vm.Treatment,
                PetId = vm.PetId
            };

            await _healthRecords.CreateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(ownerId)) return Challenge();

            var pets = await _userService.GetPetsAsync(ownerId);

            var item = (await _healthRecords.GetAllAsync()).FirstOrDefault(r => r.Id == id);
            if (item is null) return NotFound();

            var pet = pets.FirstOrDefault(p => p.Id == item.PetId);
            if (pet is null) return Forbid();

            var vm = new HealthRecordEditViewModel
            {
                Id = item.Id,
                VetVisitDate = item.VetVisitDate,
                Diagnosis = item.Diagnosis,
                Treatment = item.Treatment,
                PetId = item.PetId,
                PetName = pet.Name
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(HealthRecordEditViewModel vm)
        {
            var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(ownerId)) return Challenge();

            var pets = await _userService.GetPetsAsync(ownerId);

            vm.PetName = pets.FirstOrDefault(p => p.Id == vm.PetId)?.Name ?? vm.PetName;

            if (!pets.Any(p => p.Id == vm.PetId))
                return Forbid();

            if (!ModelState.IsValid)
                return View(vm);

            var dto = new HealthRecordEditDto
            {
                Id = vm.Id,
                VetVisitDate = vm.VetVisitDate,
                Diagnosis = vm.Diagnosis,
                Treatment = vm.Treatment,
                PetId = vm.PetId
            };

            var updated = await _healthRecords.UpdateAsync(dto);
            if (!updated) return NotFound();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(ownerId)) return Challenge();

            var pets = await _userService.GetPetsAsync(ownerId);
            var myPetIds = pets.Select(p => p.Id).ToHashSet();

            var model = await _healthRecords.GetForDeleteAsync(id);
            if (model is null) return NotFound();

            if (!myPetIds.Contains(model.PetId))
                return Forbid();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(ownerId)) return Challenge();

            var pets = await _userService.GetPetsAsync(ownerId);
            var myPetIds = pets.Select(p => p.Id).ToHashSet();

            var model = await _healthRecords.GetForDeleteAsync(id);
            if (model is null) return NotFound();

            if (!myPetIds.Contains(model.PetId))
                return Forbid();

            var deleted = await _healthRecords.DeleteAsync(id);
            if (!deleted)
            {
                TempData["Error"] = "Cannot delete this health record.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Message"] = "Health record deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
