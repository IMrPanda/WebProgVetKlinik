using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebProgVetKlinik.Data;

namespace WebProgVetKlinik.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminUsersController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public AdminUsersController(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        // GET: AdminUsers
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();
            var vets = await _context.Veterinerler.Include(v => v.Clinic).OrderBy(v => v.FullName).ToListAsync();

            var model = new List<UserVetRowVm>();
            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                var linkedVet = vets.FirstOrDefault(v => v.UserId == u.Id);

                model.Add(new UserVetRowVm
                {
                    UserId = u.Id,
                    Email = u.Email ?? u.UserName ?? "-",
                    Roles = string.Join(", ", roles),
                    LinkedVeterinerId = linkedVet?.Id,
                    LinkedVeterinerName = linkedVet != null ? $"{linkedVet.FullName} ({linkedVet.Clinic?.Name})" : null
                });
            }

            ViewBag.Veterinerler = vets;
            return View(model);
        }

        // POST: AssignVeteriner
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignVeteriner(string userId, int? veterinerId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                TempData["Error"] = "Kullanıcı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }
            //önceden bağlı hekim varsa bağını kaldır
            var oldVets = await _context.Veterinerler.Where(v => v.UserId == userId).ToListAsync();
            foreach (var ov in oldVets)
                ov.UserId = null;

            if (veterinerId.HasValue)
            {
                var vet = await _context.Veterinerler.FindAsync(veterinerId.Value);
                if (vet == null)
                {
                    TempData["Error"] = "Seçilen veteriner bulunamadı.";
                    return RedirectToAction(nameof(Index));
                }

                vet.UserId = userId;

                if (!await _roleManager.RoleExistsAsync("Veteriner"))
                    await _roleManager.CreateAsync(new IdentityRole("Veteriner"));

                if (!await _userManager.IsInRoleAsync(user, "Veteriner"))
                    await _userManager.AddToRoleAsync(user, "Veteriner");

                TempData["Success"] = $"{user.Email} hesabı '{vet.FullName}' hekimine atandı ve Veteriner rolü verildi.";
            }
            else
            {
                if (await _userManager.IsInRoleAsync(user, "Veteriner"))
                    await _userManager.RemoveFromRoleAsync(user, "Veteriner");

                TempData["Success"] = $"{user.Email} hesabının veteriner ataması kaldırıldı.";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }

    public class UserVetRowVm
    {
        public string UserId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Roles { get; set; } = string.Empty;
        public int? LinkedVeterinerId { get; set; }
        public string? LinkedVeterinerName { get; set; }
    }
}
