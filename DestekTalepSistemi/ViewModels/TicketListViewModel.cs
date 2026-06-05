using DestekTalepSistemi.Models;

namespace DestekTalepSistemi.ViewModels;

public class TicketListViewModel
{
    public List<Ticket> Tickets { get; set; } = new();
    public TicketStatus? StatusFilter { get; set; }
    public bool IsSupport { get; set; }
}
