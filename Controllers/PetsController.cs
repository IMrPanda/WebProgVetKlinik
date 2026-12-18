using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebProgVetKlinik.Models;
using WebProgVetKlinik.Services;

namespace WebProgVetKlinik.Controllers
{
    [Authorize]
    public class PetsController : Controller
    {
        private readonly IPetService _petService;

        public PetsController(IPetService petService)
        {
            _petService = petService;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // GET: Pets
        public async Task<IActionResult> Index()
        {
            var pets = await _petService.GetByUserIdAsync(CurrentUserId);
            return View(pets);
        }

        // GET: Create
        public IActionResult Create()
        {
            return View(new Hayvan());
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Tür,Irk,Age")] Hayvan pet)
        {
            if (!ModelState.IsValid)
                return View(pet);

            pet.UserId = CurrentUserId;
            await _petService.CreateAsync(pet);

            TempData["Success"] = "Evcil hayvanınız başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int id)
        {
            var pet = await _petService.GetByIdAsync(id, CurrentUserId);
            if (pet == null)
                return NotFound();

            return View(pet);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Tür,Irk,Age")] Hayvan pet)
        {
            if (id != pet.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(pet);

            var result = await _petService.UpdateAsync(pet, CurrentUserId);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage!);
                return View(pet);
            }

            TempData["Success"] = "Evcil hayvan bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Delete
        public async Task<IActionResult> Delete(int id)
        {
            var pet = await _petService.GetByIdAsync(id, CurrentUserId);
            if (pet == null)
                return NotFound();

            return View(pet);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _petService.DeleteAsync(id, CurrentUserId);
            if (!result.Success)
                TempData["Error"] = result.ErrorMessage;
            else
                TempData["Success"] = "Evcil hayvan silindi.";

            return RedirectToAction(nameof(Index));
        }
    }
}
