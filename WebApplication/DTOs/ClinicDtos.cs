namespace WebApplication.DTOs
{
    public class VetSummaryDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public string ClinicName { get; set; } = string.Empty;
        public List<string> Services { get; set; } = new();
    }

    public class AvailableSlotDto
    {
        public int VeterinarianId { get; set; }
        public string VeterinarianName { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public List<string> AvailableTimes { get; set; } = new();
    }

    public class PetSummaryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty;
        public string Breed { get; set; } = string.Empty;
        public double WeightKg { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public string OwnerEmail { get; set; } = string.Empty;
    }

    public class VaccinationDto
    {
        public int Id { get; set; }
        public string PetName { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;
        public string VaccineName { get; set; } = string.Empty;
        public string AdministeredDate { get; set; } = string.Empty;
        public string? NextDueDate { get; set; }
        public string? Notes { get; set; }
    }

    public class AppointmentDto
    {
        public int Id { get; set; }
        public string PetName { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;
        public string VeterinarianName { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string AppointmentDate { get; set; } = string.Empty;
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? VeterinarianNotes { get; set; }
    }

    public class CreateAppointmentRequest
    {
        public int PetId { get; set; }
        public int VeterinarianId { get; set; }
        public int ServiceItemId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan StartTime { get; set; }
    }
}