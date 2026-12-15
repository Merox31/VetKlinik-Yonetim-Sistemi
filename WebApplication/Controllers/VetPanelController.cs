using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication.Data;
using WebApplication.Models;
using WebApplication.Services;

namespace WebApplication.Controllers
{
    [Authorize(Roles = "Veteriner")]
    public class VetPanelController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IClinicService _clinicService;

        public VetPanelController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IClinicService clinicService)
        {
            _context = context;
            _userManager = userManager;
            _clinicService = clinicService;
        }

        // Hekimin Kendi Randevuları
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User)!;
            var vet = await _context.Veterinarians.FirstOrDefaultAsync(v => v.UserId == userId);

            if (vet == null)
            {
                ViewBag.Warning = "Hesabınıza bağlı bir veteriner hekim profili bulunamadı. Lütfen Admin ile iletişime geçin.";
                return View(new List<Appointment>());
            }

            ViewBag.VetName = vet.FullName;

            var appointments = await _context.Appointments
                .Include(a => a.Pet).ThenInclude(p => p!.Owner)
                .Include(a => a.Pet).ThenInclude(p => p!.Vaccinations)
                .Include(a => a.ServiceItem)
                .Where(a => a.VeterinarianId == vet.Id)
                .OrderByDescending(a => a.AppointmentDateTime)
                .ToListAsync();

            return View(appointments);
        }

        // Randevu Onayla / Reddet / Tamamla + Muayene Notu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int appointmentId, AppointmentStatus status, string? examinationNote)
        {
            var result = await _clinicService.UpdateAppointmentStatusAsync(appointmentId, status, examinationNote);
            if (result.Success)
                TempData["Success"] = result.Message;
            else
                TempData["Error"] = result.Message;

            return RedirectToAction(nameof(Index));
        }

        // Hastaya Aşı Kaydı Ekleme (GET)
        [HttpGet]
        public async Task<IActionResult> AddVaccination(int petId)
        {
            var pet = await _context.Pets.Include(p => p.Owner).FirstOrDefaultAsync(p => p.Id == petId);
            if (pet == null) return NotFound();

            ViewBag.Pet = pet;
            return View(new VaccinationRecord
            {
                PetId = pet.Id,
                AdministeredDate = DateTime.Today,
                NextDueDate = DateTime.Today.AddYears(1)
            });
        }

        // Hastaya Aşı Kaydı Ekleme (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddVaccination(VaccinationRecord model)
        {
            ModelState.Remove("Pet");
            if (!ModelState.IsValid)
            {
                ViewBag.Pet = await _context.Pets.FindAsync(model.PetId);
                return View(model);
            }

            _context.VaccinationRecords.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"{model.VaccineName} aşısı hastanın karnesine işlendi.";
            return RedirectToAction(nameof(Index));
        }

        // Aşı Kaydı Düzenleme (GET)
        [HttpGet]
        public async Task<IActionResult> EditVaccination(int id)
        {
            var vac = await _context.VaccinationRecords.Include(v => v.Pet).FirstOrDefaultAsync(v => v.Id == id);
            if (vac == null) return NotFound();

            ViewBag.Pet = vac.Pet;
            return View(vac);
        }

        // Aşı Kaydı Düzenleme (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditVaccination(int id, VaccinationRecord model)
        {
            if (id != model.Id) return BadRequest();

            var vac = await _context.VaccinationRecords.FindAsync(id);
            if (vac == null) return NotFound();

            ModelState.Remove("Pet");
            if (!ModelState.IsValid)
            {
                ViewBag.Pet = await _context.Pets.FindAsync(vac.PetId);
                return View(model);
            }

            vac.VaccineName = model.VaccineName;
            vac.AdministeredDate = model.AdministeredDate;
            vac.NextDueDate = model.NextDueDate;
            vac.Notes = model.Notes;

            await _context.SaveChangesAsync();
            TempData["Success"] = "Aşı kaydı güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // Aşı Kaydı Silme (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteVaccination(int id)
        {
            var vac = await _context.VaccinationRecords.FindAsync(id);
            if (vac == null) return NotFound();

            _context.VaccinationRecords.Remove(vac);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Aşı kaydı silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}