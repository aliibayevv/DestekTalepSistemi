using DestekTalepSistemi.Models;

namespace DestekTalepSistemi.Helpers;

public static class StatusExtensions
{
    public static string TurkceAd(this TicketStatus s) => s switch
    {
        TicketStatus.Acik => "Açık",
        TicketStatus.Cozuldu => "Çözüldü",
        TicketStatus.Kapandi => "Kapandı",
        _ => s.ToString()
    };

    public static string BadgeClass(this TicketStatus s) => s switch
    {
        TicketStatus.Acik => "bg-danger",
        TicketStatus.Cozuldu => "bg-success",
        TicketStatus.Kapandi => "bg-secondary",
        _ => "bg-light text-dark"
    };
}
