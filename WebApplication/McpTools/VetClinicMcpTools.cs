using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Security.Claims;
using WebApplication.Data;
using WebApplication.DTOs;
using WebApplication.Services;

namespace WebApplication.McpTools
{
    [McpServerToolType]
    public class VetClinicMcpTools
    {
        private readonly IClinicService _clinicService;
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public VetClinicMcpTools(
            IClinicService clinicService,
            ApplicationDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _clinicService = clinicService;
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        private (string? UserId, bool IsStaff) GetCurrentUserContext()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null || user.Identity?.IsAuthenticated != true)
                return (null, false);

            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var isStaff = user.IsInRole("Admin") || user.IsInRole("Veteriner");
            return (userId, isStaff);
        }

        [McpServerTool, Description("Klinikteki veteriner hekimleri ve uzmanlık alanlarını listeler. İsteğe bağlı olarak uzmanlık alanına göre filtreleme yapar.")]
        public async Task<List<VetSummaryDto>> ListVeterinarians(
            [Description("Filtrelenecek uzmanlık alanı (ör: Cerrahi, İç Hastalıkları). Boş bırakılırsa tüm hekimler gelir.")] string? specialty = null)
        {
            return await _clinicService.GetAllVeterinariansAsync(specialty);
        }

        [McpServerTool, Description("Belirli bir veteriner hekimin, seçilen tarih ve hizmet türü için uygun (boş) randevu saatlerini getirir.")]
        public async Task<AvailableSlotDto?> CheckVeterinarianAvailability(
            [Description("Veteriner hekim ID numarası")] int veterinarianId,
            [Description("Kontrol edilecek tarih (YYYY-AA-GG formatında, ör: 2026-12-15)")] string date,
            [Description("Hizmet ID numarası (ör: 1 = Genel Muayene, 2 = Aşı)")] int serviceItemId)
        {
            if (!DateTime.TryParse(date, out var parsedDate))
                return null;

            return await _clinicService.GetAvailableSlotsAsync(veterinarianId, parsedDate, serviceItemId);
        }

        [McpServerTool, Description("Oturum açmış kullanıcının yetkisi dahilindeki evcil hayvanları arar (Üyeler yalnızca kendi hayvanlarını görebilir).")]
        public async Task<List<PetSummaryDto>> SearchPatients(
            [Description("Aranacak hayvan adı veya türü (ör: Pamuk, Kedi)")] string query)
        {
            var (userId, isStaff) = GetCurrentUserContext();
            if (string.IsNullOrEmpty(userId))
                return new List<PetSummaryDto>();

            var allMatches = await _clinicService.SearchPetsAsync(query);

            if (isStaff)
                return allMatches;

            // Üye ise sadece kendi hayvanlarının ID'lerini filtrele
            var myPetIds = await _context.Pets
                .Where(p => p.OwnerId == userId)
                .Select(p => p.Id)
                .ToListAsync();

            return allMatches.Where(p => myPetIds.Contains(p.Id)).ToList();
        }

        [McpServerTool, Description("Belirli bir evcil hayvanın geçmiş ve planlanan tüm aşı kayıtlarını getirir (Yetki kontrollü).")]
        public async Task<List<VaccinationDto>> GetPetVaccinationHistory(
            [Description("Evcil hayvan ID numarası")] int petId)
        {
            var (userId, isStaff) = GetCurrentUserContext();
            if (string.IsNullOrEmpty(userId))
                return new List<VaccinationDto>();

            if (!isStaff)
            {
                bool isMyPet = await _context.Pets.AnyAsync(p => p.Id == petId && p.OwnerId == userId);
                if (!isMyPet)
                    return new List<VaccinationDto>();
            }

            return await _clinicService.GetPetVaccinationsAsync(petId);
        }

        [McpServerTool, Description("Önümüzdeki belirli gün sayısı içinde aşı zamanı yaklaşan evcil hayvanları listeler (Üyeler yalnızca kendi hayvanlarını görür).")]
        public async Task<List<VaccinationDto>> GetUpcomingVaccinations(
            [Description("Kaç gün ilerisine kadar kontrol edileceği (varsayılan: 30)")] int daysAhead = 30)
        {
            var (userId, isStaff) = GetCurrentUserContext();
            if (string.IsNullOrEmpty(userId))
                return new List<VaccinationDto>();

            var upcoming = await _clinicService.GetUpcomingVaccinationsAsync(daysAhead);

            if (isStaff)
                return upcoming;

            var myPetNames = await _context.Pets
                .Where(p => p.OwnerId == userId)
                .Select(p => p.Name)
                .ToListAsync();

            return upcoming.Where(v => myPetNames.Contains(v.PetName)).ToList();
        }
    }
}