using Microsoft.EntityFrameworkCore;
using WebApplication.Data;
using WebApplication.DTOs;
using WebApplication.Models;

namespace WebApplication.Services
{
    public class ClinicService : IClinicService
    {
        private readonly ApplicationDbContext _context;

        public ClinicService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<VetSummaryDto>> GetAllVeterinariansAsync(string? specialty = null)
        {
            var query = _context.Veterinarians
                .Include(v => v.Clinic)
                .Include(v => v.Services)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(specialty))
            {
                query = query.Where(v => v.Specialty.Contains(specialty));
            }

            return await query.Select(v => new VetSummaryDto
            {
                Id = v.Id,
                FullName = v.FullName,
                Specialty = v.Specialty,
                ClinicName = v.Clinic != null ? v.Clinic.Name : "-",
                Services = v.Services.Select(s => s.Name).ToList()
            }).ToListAsync();
        }

        public async Task<AvailableSlotDto?> GetAvailableSlotsAsync(int veterinarianId, DateTime date, int serviceItemId)
        {
            var vet = await _context.Veterinarians
                .Include(v => v.Schedules)
                .FirstOrDefaultAsync(v => v.Id == veterinarianId);

            var service = await _context.ServiceItems.FindAsync(serviceItemId);
            if (vet == null || service == null) return null;

            var schedule = vet.Schedules.FirstOrDefault(s => s.DayOfWeek == date.DayOfWeek);
            if (schedule == null)
            {
                return new AvailableSlotDto
                {
                    VeterinarianId = vet.Id,
                    VeterinarianName = vet.FullName,
                    Date = date.ToString("yyyy-MM-dd"),
                    AvailableTimes = new List<string>()
                };
            }

            // O günkü reddedilmemiş randevuları çek
            var existingAppointments = await _context.Appointments
                .Where(a => a.VeterinarianId == veterinarianId
                            && a.AppointmentDateTime.Date == date.Date
                            && a.Status != AppointmentStatus.Reddedildi)
                .ToListAsync();

            var availableSlots = new List<string>();
            var duration = TimeSpan.FromMinutes(service.DurationMinutes);
            var step = TimeSpan.FromMinutes(30);

            for (var time = schedule.StartTime; time + duration <= schedule.EndTime; time += step)
            {
                var candidateEnd = time + duration;
                bool isOverlapping = existingAppointments.Any(a =>
                {
                    var existingStart = a.AppointmentDateTime.TimeOfDay;
                    var existingEnd = existingStart + TimeSpan.FromMinutes(a.DurationMinutes);
                    return time < existingEnd && candidateEnd > existingStart;
                });

                if (!isOverlapping)
                {
                    availableSlots.Add(time.ToString(@"hh\:mm"));
                }
            }

            return new AvailableSlotDto
            {
                VeterinarianId = vet.Id,
                VeterinarianName = vet.FullName,
                Date = date.ToString("yyyy-MM-dd"),
                AvailableTimes = availableSlots
            };
        }

        public async Task<List<PetSummaryDto>> GetPetsByOwnerAsync(string ownerId)
        {
            return await _context.Pets
                .Include(p => p.Owner)
                .Where(p => p.OwnerId == ownerId)
                .Select(p => new PetSummaryDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Species = p.Species,
                    Breed = p.Breed,
                    WeightKg = p.WeightKg,
                    OwnerName = p.Owner != null ? p.Owner.FullName : "-",
                    OwnerEmail = p.Owner != null ? p.Owner.Email ?? "-" : "-"
                }).ToListAsync();
        }

        public async Task<List<PetSummaryDto>> SearchPetsAsync(string query)
        {
            var pets = _context.Pets.Include(p => p.Owner).AsQueryable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                pets = pets.Where(p => p.Name.Contains(query) || p.Species.Contains(query) || (p.Owner != null && p.Owner.FullName.Contains(query)));
            }

            return await pets.Select(p => new PetSummaryDto
            {
                Id = p.Id,
                Name = p.Name,
                Species = p.Species,
                Breed = p.Breed,
                WeightKg = p.WeightKg,
                OwnerName = p.Owner != null ? p.Owner.FullName : "-",
                OwnerEmail = p.Owner != null ? p.Owner.Email ?? "-" : "-"
            }).ToListAsync();
        }

        public async Task<List<VaccinationDto>> GetPetVaccinationsAsync(int petId)
        {
            return await _context.VaccinationRecords
                .Include(v => v.Pet)
                .ThenInclude(p => p!.Owner)
                .Where(v => v.PetId == petId)
                .OrderByDescending(v => v.AdministeredDate)
                .Select(v => new VaccinationDto
                {
                    Id = v.Id,
                    PetName = v.Pet != null ? v.Pet.Name : "-",
                    OwnerName = v.Pet != null && v.Pet.Owner != null ? v.Pet.Owner.FullName : "-",
                    VaccineName = v.VaccineName,
                    AdministeredDate = v.AdministeredDate.ToString("yyyy-MM-dd"),
                    NextDueDate = v.NextDueDate.HasValue ? v.NextDueDate.Value.ToString("yyyy-MM-dd") : null,
                    Notes = v.Notes
                }).ToListAsync();
        }

        public async Task<List<VaccinationDto>> GetUpcomingVaccinationsAsync(int daysAhead = 30)
        {
            var limitDate = DateTime.Today.AddDays(daysAhead);

            return await _context.VaccinationRecords
                .Include(v => v.Pet)
                .ThenInclude(p => p!.Owner)
                .Where(v => v.NextDueDate.HasValue && v.NextDueDate.Value >= DateTime.Today && v.NextDueDate.Value <= limitDate)
                .OrderBy(v => v.NextDueDate)
                .Select(v => new VaccinationDto
                {
                    Id = v.Id,
                    PetName = v.Pet != null ? v.Pet.Name : "-",
                    OwnerName = v.Pet != null && v.Pet.Owner != null ? v.Pet.Owner.FullName : "-",
                    VaccineName = v.VaccineName,
                    AdministeredDate = v.AdministeredDate.ToString("yyyy-MM-dd"),
                    NextDueDate = v.NextDueDate!.Value.ToString("yyyy-MM-dd"),
                    Notes = v.Notes
                }).ToListAsync();
        }

        public async Task<List<AppointmentDto>> GetAppointmentsAsync(string? ownerId = null, int? vetId = null, DateTime? date = null)
        {
            var query = _context.Appointments
                .Include(a => a.Pet).ThenInclude(p => p!.Owner)
                .Include(a => a.Veterinarian)
                .Include(a => a.ServiceItem)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(ownerId))
                query = query.Where(a => a.Pet != null && a.Pet.OwnerId == ownerId);

            if (vetId.HasValue)
                query = query.Where(a => a.VeterinarianId == vetId.Value);

            if (date.HasValue)
                query = query.Where(a => a.AppointmentDateTime.Date == date.Value.Date);

            var list = await query
                .OrderByDescending(a => a.AppointmentDateTime)
                .ToListAsync();

            return list.Select(a => new AppointmentDto
            {
                Id = a.Id,
                PetName = a.Pet != null ? a.Pet.Name : "-",
                OwnerName = a.Pet != null && a.Pet.Owner != null ? a.Pet.Owner.FullName : "-",
                VeterinarianName = a.Veterinarian != null ? a.Veterinarian.FullName : "-",
                ServiceName = a.ServiceItem != null ? a.ServiceItem.Name : "-",
                Price = a.Price > 0 ? a.Price : (a.ServiceItem != null ? a.ServiceItem.Price : 0),
                AppointmentDate = a.AppointmentDateTime.ToString("yyyy-MM-dd"),
                StartTime = a.AppointmentDateTime.ToString("HH:mm"),
                EndTime = a.AppointmentDateTime.AddMinutes(a.DurationMinutes).ToString("HH:mm"),
                Status = a.Status.ToString(),
                VeterinarianNotes = a.ExaminationNote
            }).ToList();
        }

        public async Task<(bool Success, string Message, Appointment? Appointment)> CreateAppointmentAsync(CreateAppointmentRequest request, string currentUserId)
        {
            if (request.AppointmentDate.Date < DateTime.Today)
                return (false, "Geçmiş bir tarihe randevu alınamaz.", null);

            var pet = await _context.Pets.FindAsync(request.PetId);
            if (pet == null)
                return (false, "Seçilen evcil hayvan bulunamadı.", null);

            var vet = await _context.Veterinarians
                .Include(v => v.Schedules)
                .Include(v => v.Services)
                .FirstOrDefaultAsync(v => v.Id == request.VeterinarianId);

            if (vet == null)
                return (false, "Seçilen veteriner hekim bulunamadı.", null);

            var service = await _context.ServiceItems.FindAsync(request.ServiceItemId);
            if (service == null)
                return (false, "Seçilen hizmet bulunamadı.", null);

            if (!vet.Services.Any(s => s.Id == service.Id))
                return (false, $"{vet.FullName} bu hizmeti ({service.Name}) vermemektedir.", null);

            var endTime = request.StartTime + TimeSpan.FromMinutes(service.DurationMinutes);

            var schedule = vet.Schedules.FirstOrDefault(s => s.DayOfWeek == request.AppointmentDate.DayOfWeek);
            if (schedule == null || request.StartTime < schedule.StartTime || endTime > schedule.EndTime)
                return (false, "Seçilen gün veya saat veteriner hekimin çalışma saatleri dışındadır.", null);

            var dayAppointments = await _context.Appointments
                .Where(a => a.VeterinarianId == request.VeterinarianId &&
                            a.AppointmentDateTime.Date == request.AppointmentDate.Date &&
                            a.Status != AppointmentStatus.Reddedildi)
                .ToListAsync();

            bool hasConflict = dayAppointments.Any(a =>
            {
                var existingStart = a.AppointmentDateTime.TimeOfDay;
                var existingEnd = existingStart + TimeSpan.FromMinutes(a.DurationMinutes);
                return request.StartTime < existingEnd && endTime > existingStart;
            });

            if (hasConflict)
                return (false, "Seçilen saat aralığında veteriner hekimin başka bir randevusu mevcut.", null);

            var appointment = new Appointment
            {
                PetId = request.PetId,
                VeterinarianId = request.VeterinarianId,
                ServiceItemId = request.ServiceItemId,
                AppointmentDateTime = request.AppointmentDate.Date + request.StartTime,
                DurationMinutes = service.DurationMinutes,
                Price = service.Price,
                Status = AppointmentStatus.Bekliyor
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return (true, "Randevu talebiniz başarıyla oluşturuldu.", appointment);
        }

        public async Task<(bool Success, string Message)> UpdateAppointmentStatusAsync(int appointmentId, AppointmentStatus newStatus, string? vetNotes = null)
        {
            var appointment = await _context.Appointments.FindAsync(appointmentId);
            if (appointment == null)
                return (false, "Randevu bulunamadı.");

            appointment.Status = newStatus;
            if (!string.IsNullOrWhiteSpace(vetNotes))
                appointment.ExaminationNote = vetNotes;

            await _context.SaveChangesAsync();
            return (true, "Randevu durumu güncellendi.");
        }
    }
}