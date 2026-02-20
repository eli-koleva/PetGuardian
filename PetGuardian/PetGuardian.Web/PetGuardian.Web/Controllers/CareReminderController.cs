using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetGuardian.Services.Contracts;
using PetGuardian.Services.Models.CareReminders;
using PetGuardian.Web.ViewModels.CareReminders;

namespace PetGuardian.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CareRemindersController : Controller
    {
        private readonly ICareReminder _careReminders;

        public CareRemindersController(ICareReminder careReminders)
        {
            _careReminders = careReminders;
        }

        // GET: /Admin/CareReminders
        public async Task<IActionResult> Index()
        {
            var model = await _careReminders.GetAllAsync(); // returns DTO list
            return View(model);
        }

        // GET: /Admin/CareReminders/Create
        public IActionResult Create()
        {
            return View(new CareReminderCreateViewModel());
        }

        // POST: /Admin/CareReminders/Create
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

        // GET: /Admin/CareReminders/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            // Your service currently doesn't have GetForEditAsync / GetByIdAsync,
            // so we reuse GetAllAsync and pick the item.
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

        // POST: /Admin/CareReminders/Edit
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

        // GET: /Admin/CareReminders/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var model = await _careReminders.GetForDeleteAsync(id);
            if (model is null) return NotFound();

            return View(model); // you can use the DeleteDto directly in the view
        }

        // POST: /Admin/CareReminders/DeleteConfirmed/5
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
