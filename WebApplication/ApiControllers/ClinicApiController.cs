using Microsoft.AspNetCore.Mvc;
using WebApplication.DTOs;
using WebApplication.Services;

namespace WebApplication.ApiControllers
{
    [Route("api/clinic")]
    [ApiController]
    public class ClinicApiController : ControllerBase
    {
        private readonly IClinicService _clinicService;

        public ClinicApiController(IClinicService clinicService)
        {
            _clinicService = clinicService;
        }

        // GET: /api/clinic/veterinarians?specialty=Cerrahi
        [HttpGet("veterinarians")]
        public async Task<ActionResult<List<VetSummaryDto>>> GetVeterinarians([FromQuery] string? specialty)
        {
            var vets = await _clinicService.GetAllVeterinariansAsync(specialty);
            return Ok(vets);
        }

        // GET: /api/clinic/available-slots?vetId=1&date=2026-12-15&serviceId=1
        [HttpGet("available-slots")]
        public async Task<ActionResult<AvailableSlotDto>> GetAvailableSlots(
            [FromQuery] int vetId,
            [FromQuery] DateTime date,
            [FromQuery] int serviceId)
        {
            var slots = await _clinicService.GetAvailableSlotsAsync(vetId, date, serviceId);
            if (slots == null)
                return NotFound(new { message = "Veteriner hekim veya hizmet bulunamadı." });

            return Ok(slots);
        }

        // GET: /api/clinic/pets?search=Pamuk
        [HttpGet("pets")]
        public async Task<ActionResult<List<PetSummaryDto>>> SearchPets([FromQuery] string? search)
        {
            var pets = await _clinicService.SearchPetsAsync(search ?? string.Empty);
            return Ok(pets);
        }

        // GET: /api/clinic/pets/1/vaccinations
        [HttpGet("pets/{petId}/vaccinations")]
        public async Task<ActionResult<List<VaccinationDto>>> GetPetVaccinations(int petId)
        {
            var records = await _clinicService.GetPetVaccinationsAsync(petId);
            return Ok(records);
        }

        // GET: /api/clinic/vaccinations/upcoming?days=30
        [HttpGet("vaccinations/upcoming")]
        public async Task<ActionResult<List<VaccinationDto>>> GetUpcomingVaccinations([FromQuery] int days = 30)
        {
            var upcoming = await _clinicService.GetUpcomingVaccinationsAsync(days);
            return Ok(upcoming);
        }

        // GET: /api/clinic/appointments?vetId=1&date=2026-12-15
        [HttpGet("appointments")]
        public async Task<ActionResult<List<AppointmentDto>>> GetAppointments(
            [FromQuery] int? vetId,
            [FromQuery] DateTime? date)
        {
            var appointments = await _clinicService.GetAppointmentsAsync(null, vetId, date);
            return Ok(appointments);
        }
    }
}