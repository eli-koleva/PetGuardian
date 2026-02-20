using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetGuardian.Services.Contracts;
using PetGuardian.Services.Models.HealthRecords;
using PetGuardian.Web.ViewModels.HealthRecords;

namespace PetGuardian.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HealthRecordsController : Controller
    {
        private readonly IHealthRecord _healthRecords;

        public HealthRecordsController(IHealthRecord healthRecords)
        {
            _healthRecords = healthRecords;
        }

        // GET: /Admin/HealthRecords
        public async Task<IActionResult> Index()
        {
            var model = await _healthRecords.GetAllAsync(); // returns DTO list
            return View(model);
        }

        // GET: /Admin/HealthRecords/Create
        public IActionResult Create()
        {
            return View(new HealthRecordCreateViewModel());
        }

        // POST: /Admin/HealthRecords/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HealthRecordCreateViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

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

        // GET: /Admin/HealthRecords/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var item = (await _healthRecords.GetAllAsync()).FirstOrDefault(r => r.Id == id);
            if (item is null) return NotFound();

            var vm = new HealthRecordEditViewModel
            {
                Id = item.Id,
                VetVisitDate = item.VetVisitDate,
                Diagnosis = item.Diagnosis,
                Treatment = item.Treatment,
                PetId = item.PetId
            };

            return View(vm);
        }

        // POST: /Admin/HealthRecords/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(HealthRecordEditViewModel vm)
        {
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

        // GET: /Admin/HealthRecords/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var model = await _healthRecords.GetForDeleteAsync(id);
            if (model is null) return NotFound();

            return View(model); // uses HealthRecordDeleteDto
        }

        // POST: /Admin/HealthRecords/DeleteConfirmed/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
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
