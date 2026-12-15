using System.ComponentModel.DataAnnotations;

namespace WebApplication.Models
{
    public class Clinic
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Klinik adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adres zorunludur.")]
        [StringLength(250)]
        public string Address { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public TimeSpan OpeningTime { get; set; } = new TimeSpan(9, 0, 0); // 09:00

        [Required]
        public TimeSpan ClosingTime { get; set; } = new TimeSpan(18, 0, 0); // 18:00

        public ICollection<ServiceItem> Services { get; set; } = new List<ServiceItem>();
        public ICollection<Veterinarian> Veterinarians { get; set; } = new List<Veterinarian>();
    }
}