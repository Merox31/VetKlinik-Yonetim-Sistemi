using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApplication.Models;

namespace WebApplication.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await context.Database.MigrateAsync();

            // 1. Rolleri Oluştur
            string[] roles = { "Admin", "Veteriner", "Uye" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Zorunlu Admin Kullanıcısı
            string adminEmail = "b241200370@sakarya.edu.tr";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Sistem Yöneticisi (Admin)",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, "sau");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // 3. Örnek Klinik, Hizmetler, Veterinerler ve Üye Verileri
            if (!await context.Clinics.AnyAsync())
            {
                var clinic = new Clinic
                {
                    Name = "Sakarya Pati Veteriner Kliniği",
                    Address = "Serdivan, Sakarya",
                    Phone = "0264 555 0101",
                    OpeningTime = new TimeSpan(9, 0, 0),
                    ClosingTime = new TimeSpan(18, 0, 0)
                };
                context.Clinics.Add(clinic);
                await context.SaveChangesAsync();

                var s1 = new ServiceItem { Name = "Genel Muayene", Description = "Detaylı fiziksel kontrol", DurationMinutes = 30, Price = 500, ClinicId = clinic.Id };
                var s2 = new ServiceItem { Name = "Aşı Uygulaması", Description = "Karma, kuduz ve parazit aşıları", DurationMinutes = 15, Price = 400, ClinicId = clinic.Id };
                var s3 = new ServiceItem { Name = "Diş Temizliği", Description = "Ultrasonik diş taşı temizliği", DurationMinutes = 45, Price = 1200, ClinicId = clinic.Id };
                var s4 = new ServiceItem { Name = "Kısırlaştırma Operasyonu", Description = "Cerrahi operasyon ve bakım", DurationMinutes = 90, Price = 3500, ClinicId = clinic.Id };
                context.ServiceItems.AddRange(s1, s2, s3, s4);
                await context.SaveChangesAsync();

                // Veteriner 1 Hesabı
                var vet1User = new ApplicationUser { UserName = "vet1@sakarya.edu.tr", Email = "vet1@sakarya.edu.tr", FullName = "Dr. Ahmet Yılmaz", EmailConfirmed = true };
                await userManager.CreateAsync(vet1User, "sau");
                await userManager.AddToRoleAsync(vet1User, "Veteriner");

                var vet1 = new Veterinarian
                {
                    FullName = "Dr. Ahmet Yılmaz",
                    Specialty = "Küçük Hayvan & İç Hastalıkları",
                    ClinicId = clinic.Id,
                    UserId = vet1User.Id,
                    Services = new List<ServiceItem> { s1, s2, s3 }
                };

                // Veteriner 2 Hesabı
                var vet2User = new ApplicationUser { UserName = "vet2@sakarya.edu.tr", Email = "vet2@sakarya.edu.tr", FullName = "Dr. Zeynep Kaya", EmailConfirmed = true };
                await userManager.CreateAsync(vet2User, "sau");
                await userManager.AddToRoleAsync(vet2User, "Veteriner");

                var vet2 = new Veterinarian
                {
                    FullName = "Dr. Zeynep Kaya",
                    Specialty = "Cerrahi & Egzotik Hayvan",
                    ClinicId = clinic.Id,
                    UserId = vet2User.Id,
                    Services = new List<ServiceItem> { s1, s4 }
                };

                context.Veterinarians.AddRange(vet1, vet2);
                await context.SaveChangesAsync();

                // Hafta içi çalışma saatleri
                DayOfWeek[] workDays = { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday };
                foreach (var day in workDays)
                {
                    context.VeterinarianSchedules.Add(new VeterinarianSchedule { VeterinarianId = vet1.Id, DayOfWeek = day, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(17, 0, 0) });
                    context.VeterinarianSchedules.Add(new VeterinarianSchedule { VeterinarianId = vet2.Id, DayOfWeek = day, StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(18, 0, 0) });
                }

                // Örnek Hayvan Sahibi 1 (Üye)
                var memberUser = new ApplicationUser { UserName = "uye@sakarya.edu.tr", Email = "uye@sakarya.edu.tr", FullName = "Meriç Demir", EmailConfirmed = true };
                await userManager.CreateAsync(memberUser, "sau");
                await userManager.AddToRoleAsync(memberUser, "Uye");

                var pet = new Pet
                {
                    Name = "Pamuk",
                    Species = "Kedi",
                    Breed = "Scottish Fold",
                    BirthDate = new DateTime(2024, 5, 10),
                    WeightKg = 4.2,
                    OwnerId = memberUser.Id
                };
                context.Pets.Add(pet);
                await context.SaveChangesAsync();

                context.VaccinationRecords.AddRange(
                    new VaccinationRecord { PetId = pet.Id, VaccineName = "Karma Aşı", AdministeredDate = DateTime.Today.AddMonths(-6), NextDueDate = DateTime.Today.AddMonths(6), Notes = "Sorunsuz uygulandı" },
                    new VaccinationRecord { PetId = pet.Id, VaccineName = "Kuduz Aşısı", AdministeredDate = DateTime.Today.AddMonths(-11), NextDueDate = DateTime.Today.AddDays(15), Notes = "Yaklaşan doz" }
                );

                await context.SaveChangesAsync();
            }

            // 4. İkinci Üye ve Örnek Randevu (İzolasyon ve Veteriner Paneli Testi İçin)
            if (await userManager.FindByEmailAsync("uye2@sakarya.edu.tr") == null)
            {
                var member2 = new ApplicationUser { UserName = "uye2@sakarya.edu.tr", Email = "uye2@sakarya.edu.tr", FullName = "Ayşe Kara", EmailConfirmed = true };
                await userManager.CreateAsync(member2, "sau");
                await userManager.AddToRoleAsync(member2, "Uye");

                var pet2 = new Pet
                {
                    Name = "Karabaş",
                    Species = "Köpek",
                    Breed = "Golden Retriever",
                    BirthDate = new DateTime(2023, 3, 20),
                    WeightKg = 28.5,
                    OwnerId = member2.Id
                };
                context.Pets.Add(pet2);
                await context.SaveChangesAsync();

                var vet1 = await context.Veterinarians.FirstOrDefaultAsync();
                var service1 = await context.ServiceItems.FirstOrDefaultAsync();
                if (vet1 != null && service1 != null)
                {
                    context.Appointments.Add(new Appointment
                    {
                        PetId = pet2.Id,
                        VeterinarianId = vet1.Id,
                        ServiceItemId = service1.Id,
                        AppointmentDateTime = DateTime.Today.AddDays(2).AddHours(10),
                        DurationMinutes = service1.DurationMinutes,
                        Price = service1.Price,
                        Status = AppointmentStatus.Bekliyor,
                        ExaminationNote = "Genel kontrol randevusu"
                    });
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}