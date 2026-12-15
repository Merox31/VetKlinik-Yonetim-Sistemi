using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace WebApplication.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        // Hayvan sahibiyse sahip olduğu hayvanlar
        public ICollection<Pet> Pets { get; set; } = new List<Pet>();

        // Veteriner hekimse hekim profili
        public Veterinarian? VeterinarianProfile { get; set; }
    }
}