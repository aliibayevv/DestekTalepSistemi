using DestekTalepSistemi.Models;
using DestekTalepSistemi.Services;

namespace DestekTalepSistemi.Data;

// Proje ilk ayaga kalktiginda varsayilan kullanicilari ve ornek talepleri ekler.
public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Users.Any())
            return;

        var destek = new AppUser
        {
            FullName = "Destek Yetkilisi",
            Email = "destek@firma.com",
            Role = "Destek",
            PasswordHash = PasswordHelper.Hash("Destek123")
        };

        var musteri = new AppUser
        {
            FullName = "Ahmet Musteri",
            Email = "musteri@firma.com",
            Role = "Musteri",
            PasswordHash = PasswordHelper.Hash("Musteri123")
        };

        db.Users.AddRange(destek, musteri);
        db.SaveChanges();

        db.Tickets.AddRange(
            new Ticket
            {
                Title = "Yazici kagit sikistiriyor",
                Description = "Ofisteki yazici surekli kagit sikistiriyor, ciktiyi alamiyorum.",
                Status = TicketStatus.Acik,
                CreatedById = musteri.Id,
                CreatedAt = DateTime.Now.AddDays(-2)
            },
            new Ticket
            {
                Title = "E-posta gonderemiyorum",
                Description = "Outlook hesabimdan mail atmaya calistigimda hata aliyorum.",
                Status = TicketStatus.Cozuldu,
                CreatedById = musteri.Id,
                AssignedToId = destek.Id,
                CreatedAt = DateTime.Now.AddDays(-1)
            }
        );
        db.SaveChanges();
    }
}
