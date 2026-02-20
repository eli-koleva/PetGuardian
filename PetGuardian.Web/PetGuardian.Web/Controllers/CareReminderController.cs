using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetGuardian.Services.Contracts;
using PetGuardian.Services.Models.CareReminders;
using PetGuardian.Web.ViewModels.CareReminders;

namespace PetGuardian.Web.Areas.Admin.Controllers
{
   // [Area("Admin")]
   // [Authorize(Roles = "Admin")]
    public class CareRemindersController : Controller
    {
        private readonly ICareReminder _careReminders;

        public CareRemindersController(ICareReminder careReminders)
        {
            _careReminders = careReminders;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _careReminders.GetAllAsync(); 
            return View(model);
        }

        public IActionResult Create()
        {
            return View(new CareReminderCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CareReminderCreateViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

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

            var item = (await _careReminders.GetAllAsync()).FirstOrDefault(r => r.Id == id);
            if (item is null) return NotFound();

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
            var model = await _careReminders.GetForDeleteAsync(id);
            if (model is null) return NotFound();

            return View(model); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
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
