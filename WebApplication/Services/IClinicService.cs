using WebApplication.DTOs;
using WebApplication.Models;

namespace WebApplication.Services
{
    public interface IClinicService
    {
        // Veteriner ve Müsaitlik İşlemleri
        Task<List<VetSummaryDto>> GetAllVeterinariansAsync(string? specialty = null);
        Task<AvailableSlotDto?> GetAvailableSlotsAsync(int veterinarianId, DateTime date, int serviceItemId);

        // Hasta (Pet) ve Aşı Takibi
        Task<List<PetSummaryDto>> GetPetsByOwnerAsync(string ownerId);
        Task<List<PetSummaryDto>> SearchPetsAsync(string query);
        Task<List<VaccinationDto>> GetPetVaccinationsAsync(int petId);
        Task<List<VaccinationDto>> GetUpcomingVaccinationsAsync(int daysAhead = 30);

        // Randevu Yönetimi ve Çakışma Kontrolü
        Task<List<AppointmentDto>> GetAppointmentsAsync(string? ownerId = null, int? vetId = null, DateTime? date = null);
        Task<(bool Success, string Message, Appointment? Appointment)> CreateAppointmentAsync(CreateAppointmentRequest request, string currentUserId);
        Task<(bool Success, string Message)> UpdateAppointmentStatusAsync(int appointmentId, AppointmentStatus newStatus, string? vetNotes = null);
    }
}