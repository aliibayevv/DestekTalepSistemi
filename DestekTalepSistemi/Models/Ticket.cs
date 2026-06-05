using System.ComponentModel.DataAnnotations;

namespace DestekTalepSistemi.Models;

public class Ticket
{
    public int Id { get; set; }

    [Required]
    [StringLength(120, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    public TicketStatus Status { get; set; } = TicketStatus.Acik;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Talebi olusturan musteri
    public int CreatedById { get; set; }
    public AppUser? CreatedBy { get; set; }

    // Talebi ustlenen destek personeli (bos olabilir)
    public int? AssignedToId { get; set; }
    public AppUser? AssignedTo { get; set; }

    public ICollection<TicketReply> Replies { get; set; } = new List<TicketReply>();
}
