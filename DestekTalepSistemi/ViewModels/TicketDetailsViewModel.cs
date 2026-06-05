using DestekTalepSistemi.Models;

namespace DestekTalepSistemi.ViewModels;

public class TicketDetailsViewModel
{
    public Ticket Ticket { get; set; } = null!;
    public bool IsSupport { get; set; }
}
