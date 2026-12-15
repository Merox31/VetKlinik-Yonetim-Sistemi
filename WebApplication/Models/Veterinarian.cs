using System.ComponentModel.DataAnnotations;

namespace WebApplication.Models
{
    public class Veterinarian
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hekim adı soyadı zorunludur.")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [StringLength(150)]
        public string Specialty { get; set; } = string.Empty; // Örn: Küçük Hayvan, Cerrahi, Egzotik

        public int ClinicId { get; set; }
        public Clinic? Clinic { get; set; }

        // Veterinerin sisteme giriş yapacağı kullanıcı hesabı
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public ICollection<ServiceItem> Services { get; set; } = new List<ServiceItem>();
        public ICollection<VeterinarianSchedule> Schedules { get; set; } = new List<VeterinarianSchedule>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}