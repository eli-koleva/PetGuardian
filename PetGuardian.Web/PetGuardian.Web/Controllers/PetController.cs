using Microsoft.AspNetCore.Mvc;
using PetGuardian.Services.Contracts;

namespace PetGuardian.Web.Controllers
{
    public class PetController : Controller
    {
        private readonly IPetService _pets;

        public PetController(IPetService pets)
        {
            _pets = pets;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _pets.GetAllAsync();

            return View(model);
        }
    }
}
