using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication.Data;
using WebApplication.DTOs;
using WebApplication.Models;
using WebApplication.Services;

namespace WebApplication.Controllers
{
    [Authorize(Roles = "Uye")]
    public class OwnerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IClinicService _clinicService;

        public OwnerController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IClinicService clinicService)
        {
            _context = context;
            _userManager = userManager;
            _clinicService = clinicService;
        }

        // Evcil Hayvanlarım Listesi
        public async Task<IActionResult> MyPets()
        {
            var userId = _userManager.GetUserId(User)!;
            var pets = await _context.Pets
                .Include(p => p.Vaccinations)
                .Where(p => p.OwnerId == userId)
                .ToListAsync();

            return View(pets);
        }

        // Yeni Evcil Hayvan Ekleme (GET)
        [HttpGet]
        public IActionResult AddPet()
        {
            return View();
        }

        // Yeni Evcil Hayvan Ekleme (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddPet(Pet model)
        {
            model.OwnerId = _userManager.GetUserId(User)!;
            ModelState.Remove("OwnerId");
            ModelState.Remove("Owner");

            if (!ModelState.IsValid) return View(model);

            _context.Pets.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"{model.Name} başarıyla kaydedildi.";
            return RedirectToAction(nameof(MyPets));
        }

        // Evcil Hayvan Düzenleme (GET - IDOR Korumalı)
        [HttpGet]
        public async Task<IActionResult> EditPet(int id)
        {
            var userId = _userManager.GetUserId(User)!;
            var pet = await _context.Pets.FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == userId);
            if (pet == null) return NotFound();

            return View(pet);
        }

        // Evcil Hayvan Düzenleme (POST - IDOR Korumalı)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPet(int id, Pet model)
        {
            if (id != model.Id) return BadRequest();

            var userId = _userManager.GetUserId(User)!;
            var pet = await _context.Pets.FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == userId);
            if (pet == null) return NotFound();

            ModelState.Remove("OwnerId");
            ModelState.Remove("Owner");
            if (!ModelState.IsValid) return View(model);

            pet.Name = model.Name;
            pet.Species = model.Species;
            pet.Breed = model.Breed;
            pet.BirthDate = model.BirthDate;
            pet.WeightKg = model.WeightKg;

            await _context.SaveChangesAsync();
            TempData["Success"] = $"{pet.Name} bilgileri güncellendi.";
            return RedirectToAction(nameof(MyPets));
        }

        // Evcil Hayvan Silme (POST - IDOR Korumalı)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePet(int id)
        {
            var userId = _userManager.GetUserId(User)!;
            var pet = await _context.Pets.FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == userId);
            if (pet == null) return NotFound();

            _context.Pets.Remove(pet);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"{pet.Name} kaydı silindi.";
            return RedirectToAction(nameof(MyPets));
        }

        // Randevularım Listesi
        public async Task<IActionResult> Appointments()
        {
            var userId = _userManager.GetUserId(User)!;
            var appointments = await _clinicService.GetAppointmentsAsync(ownerId: userId);
            return View(appointments);
        }

        // Bekleyen Randevuyu İptal Etme / Silme (POST - IDOR Korumalı)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelAppointment(int id)
        {
            var userId = _userManager.GetUserId(User)!;
            var appointment = await _context.Appointments
                .Include(a => a.Pet)
                .FirstOrDefaultAsync(a => a.Id == id && a.Pet != null && a.Pet.OwnerId == userId);

            if (appointment == null) return NotFound();

            if (appointment.Status != AppointmentStatus.Bekliyor)
            {
                TempData["Error"] = "Yalnızca onay bekleyen randevular iptal edilebilir.";
                return RedirectToAction(nameof(Appointments));
            }

            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Randevunuz iptal edildi ve silindi.";
            return RedirectToAction(nameof(Appointments));
        }

        // Yeni Randevu Alma (GET)
        [HttpGet]
        public async Task<IActionResult> BookAppointment()
        {
            var userId = _userManager.GetUserId(User)!;
            var myPets = await _context.Pets.Where(p => p.OwnerId == userId).ToListAsync();

            if (!myPets.Any())
            {
                TempData["Error"] = "Randevu alabilmek için önce en az bir evcil hayvan eklemelisiniz.";
                return RedirectToAction(nameof(AddPet));
            }

            ViewBag.Pets = new SelectList(myPets, "Id", "Name");
            ViewBag.Veterinarians = new SelectList(await _context.Veterinarians.ToListAsync(), "Id", "FullName");
            ViewBag.Services = new SelectList(await _context.ServiceItems.ToListAsync(), "Id", "Name");

            return View(new CreateAppointmentRequest
            {
                AppointmentDate = DateTime.Today.AddDays(1),
                StartTime = new TimeSpan(10, 0, 0)
            });
        }

        // Yeni Randevu Alma (POST - Ortak Servis Üzerinden Çakışma Kontrollü)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookAppointment(CreateAppointmentRequest request)
        {
            var userId = _userManager.GetUserId(User)!;
            var result = await _clinicService.CreateAppointmentAsync(request, userId);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
                return RedirectToAction(nameof(Appointments));
            }

            ModelState.AddModelError(string.Empty, result.Message);

            var myPets = await _context.Pets.Where(p => p.OwnerId == userId).ToListAsync();
            ViewBag.Pets = new SelectList(myPets, "Id", "Name", request.PetId);
            ViewBag.Veterinarians = new SelectList(await _context.Veterinarians.ToListAsync(), "Id", "FullName", request.VeterinarianId);
            ViewBag.Services = new SelectList(await _context.ServiceItems.ToListAsync(), "Id", "Name", request.ServiceItemId);

            return View(request);
        }
    }
}