using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PetGuardian.Services.Contracts;
using PetGuardian.Services.Models.CareReminders;
using PetGuardian.Web.ViewModels.CareReminders;
using System.Security.Claims;

namespace PetGuardian.Web.Controllers
{
    [Authorize]
    public class CareReminderController : Controller
    {
        private readonly ICareReminder _careReminders;
        private readonly IPUserService _userService;

        public CareReminderController(ICareReminder careReminders, IPUserService userService)
        {
            _careReminders = careReminders;
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(ownerId)) return Challenge();

            var myPets = await _userService.GetPetsAsync(ownerId);

            var petNames = myPets.ToDictionary(p => p.Id, p => p.Name);
            ViewBag.PetNames = petNames;

            var model = await _careReminders.GetAllAsync();
            var onlyMine = model.Where(r => petNames.ContainsKey(r.PetId)).ToList();

            return View(onlyMine);
        }

        public async Task<IActionResult> Create()
        {
            var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(ownerId)) return Challenge();

            var pets = await _userService.GetPetsAsync(ownerId);
            ViewBag.Pets = new SelectList(pets, "Id", "Name");

            return View(new CareReminderCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CareReminderCreateViewModel vm)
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

            var dto = new CareReminderCreateDto
            {
                ReminderType = vm.ReminderType,
                NextDueDate = vm.NextDueDate,
                PetId = vm.PetId
            };

            await _careReminders.CreateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(ownerId)) return Challenge();

            var pets = await _userService.GetPetsAsync(ownerId);

            var item = (await _careReminders.GetAllAsync()).FirstOrDefault(r => r.Id == id);
            if (item is null) return NotFound();

            if (!pets.Any(p => p.Id == item.PetId))
                return Forbid();

            ViewBag.Pets = new SelectList(pets, "Id", "Name", item.PetId);

            var vm = new CareReminderEditViewModel
            {
                Id = item.Id,
                ReminderType = item.ReminderType,
                NextDueDate = item.NextDueDate,
                PetId = item.PetId
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CareReminderEditViewModel vm)
        {
            var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(ownerId)) return Challenge();

            var pets = await _userService.GetPetsAsync(ownerId);
            ViewBag.Pets = new SelectList(pets, "Id", "Name", vm.PetId);

            if (!pets.Any(p => p.Id == vm.PetId))
                return Forbid();

            if (!ModelState.IsValid)
                return View(vm);

            var dto = new CareReminderEditDto
            {
                Id = vm.Id,
                ReminderType = vm.ReminderType,
                NextDueDate = vm.NextDueDate,
                PetId = vm.PetId
            };

            var updated = await _careReminders.UpdateAsync(dto);
            if (!updated) return NotFound();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(ownerId)) return Challenge();

            var pets = await _userService.GetPetsAsync(ownerId);
            var myPetIds = pets.Select(p => p.Id).ToHashSet();

            var model = await _careReminders.GetForDeleteAsync(id);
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

            var model = await _careReminders.GetForDeleteAsync(id);
            if (model is null) return NotFound();

            if (!myPetIds.Contains(model.PetId))
                return Forbid();

            var deleted = await _careReminders.DeleteAsync(id);
            if (!deleted)
            {
                TempData["Error"] = "Cannot delete this care reminder.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Message"] = "Care reminder deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
