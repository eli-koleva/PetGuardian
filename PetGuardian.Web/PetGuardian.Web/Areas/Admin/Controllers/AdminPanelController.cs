using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetGuardian.Services.Contracts;
using PetGuardian.Web.ViewModels.Admin;
using System.Security.Claims;

namespace PetGuardian.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminPanelController : Controller
    {
        private readonly IPUserService _userService;

        public AdminPanelController(IPUserService userService)
        {
            _userService = userService;
        }

        public IActionResult Index() => View();


        [HttpGet]
        public async Task<IActionResult> UserManagement()
        {
            var dto = await _userService.GetAllUsersAsync();

            var vm = new UserManagementViewModel
            {
                Users = dto.Select(u => new AllUsersViewModel
                {
                    Id = u.Id,
                    Email = u.Email,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Roles = u.Roles,
                    PetsCount = u.PetsCount,
                    CareRemindersCount = u.CareRemindersCount,
                    HealthRecordsCount = u.HealthRecordsCount
                }).ToList()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            var currentAdminId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

            var result = await _userService.DeleteUserAsync(userId, currentAdminId);

            TempData[result.Success ? "Message" : "Error"] = result.Message;
            return RedirectToAction(nameof(UserManagement));
        }
    }
}
