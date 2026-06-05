using System.ComponentModel.DataAnnotations;

namespace DestekTalepSistemi.ViewModels;

public class TicketCreateViewModel
{
    [Required(ErrorMessage = "Başlık zorunludur.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "Başlık 3-120 karakter olmalıdır.")]
    [Display(Name = "Başlık")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Açıklama zorunludur.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Açıklama en az 10 karakter olmalıdır.")]
    [Display(Name = "Açıklama")]
    public string Description { get; set; } = string.Empty;
}
