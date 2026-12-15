using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication.Data;
using WebApplication.Models;

namespace WebApplication.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalPets = await _context.Pets.CountAsync();
            ViewBag.TotalVets = await _context.Veterinarians.CountAsync();
            ViewBag.TotalAppointments = await _context.Appointments.CountAsync();
            ViewBag.Clinics = new SelectList(await _context.Clinics.ToListAsync(), "Id", "Name");
            ViewBag.Users = new SelectList(await _userManager.Users.ToListAsync(), "Id", "Email");

            ViewBag.Services = await _context.ServiceItems.ToListAsync();
            ViewBag.Veterinarians = await _context.Veterinarians.Include(v => v.Clinic).ToListAsync();

            var allAppointments = await _context.Appointments
                .Include(a => a.Pet).ThenInclude(p => p!.Owner)
                .Include(a => a.Veterinarian)
                .Include(a => a.ServiceItem)
                .OrderByDescending(a => a.AppointmentDateTime)
                .ToListAsync();

            return View(allAppointments);
        }

        // Yeni Hizmet Ekleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddService(string name, int durationMinutes, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name) || durationMinutes <= 0)
            {
                TempData["Error"] = "Geçerli bir hizmet adı ve süresi giriniz.";
                return RedirectToAction(nameof(Index));
            }

            _context.ServiceItems.Add(new ServiceItem
            {
                Name = name,
                DurationMinutes = durationMinutes,
                Price = price
            });
            await _context.SaveChangesAsync();

            TempData["Success"] = $"'{name}' hizmeti eklendi.";
            return RedirectToAction(nameof(Index));
        }

        // Hizmet Güncelleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditService(int id, string name, int durationMinutes, decimal price)
        {
            var service = await _context.ServiceItems.FindAsync(id);
            if (service == null) return NotFound();

            service.Name = name;
            service.DurationMinutes = durationMinutes;
            service.Price = price;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"'{name}' hizmeti güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // Hizmet Silme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteService(int id)
        {
            var service = await _context.ServiceItems.FindAsync(id);
            if (service == null) return NotFound();

            bool hasAppointments = await _context.Appointments.AnyAsync(a => a.ServiceItemId == id);
            if (hasAppointments)
            {
                TempData["Error"] = "Bu hizmete bağlı randevular olduğu için silinemez.";
                return RedirectToAction(nameof(Index));
            }

            _context.ServiceItems.Remove(service);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Hizmet silindi.";
            return RedirectToAction(nameof(Index));
        }

        // Yeni Veteriner Hekim Kaydı ve Rol Ataması
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddVeterinarian(string fullName, string specialty, int clinicId, string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                TempData["Error"] = "Seçilen kullanıcı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            if (!await _userManager.IsInRoleAsync(user, "Veteriner"))
            {
                await _userManager.AddToRoleAsync(user, "Veteriner");
            }

            var vet = new Veterinarian
            {
                FullName = fullName,
                Specialty = specialty,
                ClinicId = clinicId,
                UserId = user.Id
            };

            _context.Veterinarians.Add(vet);
            await _context.SaveChangesAsync();

            var workDays = new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday };
            foreach (var day in workDays)
            {
                _context.VeterinarianSchedules.Add(new VeterinarianSchedule
                {
                    VeterinarianId = vet.Id,
                    DayOfWeek = day,
                    StartTime = new TimeSpan(9, 0, 0),
                    EndTime = new TimeSpan(17, 0, 0)
                });
            }
            await _context.SaveChangesAsync();

            TempData["Success"] = $"{fullName} veteriner hekim olarak atandı ve çalışma saatleri oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }

        // Veteriner Hekim Güncelleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditVeterinarian(int id, string fullName, string specialty)
        {
            var vet = await _context.Veterinarians.FindAsync(id);
            if (vet == null) return NotFound();

            vet.FullName = fullName;
            vet.Specialty = specialty;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"{fullName} bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // Veteriner Hekim Silme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteVeterinarian(int id)
        {
            var vet = await _context.Veterinarians.FindAsync(id);
            if (vet == null) return NotFound();

            bool hasAppointments = await _context.Appointments.AnyAsync(a => a.VeterinarianId == id);
            if (hasAppointments)
            {
                TempData["Error"] = "Bu hekime ait randevu kayıtları bulunduğu için silinemez.";
                return RedirectToAction(nameof(Index));
            }

            _context.Veterinarians.Remove(vet);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Veteriner hekim kaydı silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}