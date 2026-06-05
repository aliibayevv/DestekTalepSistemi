using System.ComponentModel.DataAnnotations;

namespace DestekTalepSistemi.Models;

// Bir talebe yazilan cevaplar (musteri veya destek ekibi tarafindan).
public class TicketReply
{
    public int Id { get; set; }

    [Required]
    [StringLength(2000)]
    public string Message { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public int TicketId { get; set; }
    public Ticket? Ticket { get; set; }

    public int AuthorId { get; set; }
    public AppUser? Author { get; set; }
}
