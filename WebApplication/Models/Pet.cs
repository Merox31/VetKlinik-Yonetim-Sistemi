using System.ComponentModel.DataAnnotations;

namespace WebApplication.Models
{
    public class Pet
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Evcil hayvan adı zorunludur.")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür zorunludur (Kedi, Köpek vb.).")]
        [StringLength(50)]
        public string Species { get; set; } = string.Empty;

        [Required(ErrorMessage = "Irk zorunludur.")]
        [StringLength(50)]
        public string Breed { get; set; } = string.Empty;

        [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "Kilo zorunludur.")]
        [Range(0.1, 200, ErrorMessage = "Kilo 0.1 ile 200 kg arasında olmalıdır.")]
        public double WeightKg { get; set; }

        public string? PhotoUrl { get; set; }

        [Required]
        public string OwnerId { get; set; } = string.Empty;
        public ApplicationUser? Owner { get; set; }

        public ICollection<VaccinationRecord> Vaccinations { get; set; } = new List<VaccinationRecord>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}