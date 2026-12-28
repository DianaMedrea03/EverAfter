using System.ComponentModel.DataAnnotations;

namespace EverAfter.Web.Models;

public class Guest
{
    public int ID { get; set; }

    [Required(ErrorMessage = "Numele invitatului este obligatoriu.")]
    [StringLength(100)]
    [Display(Name = "Nume și prenume")]
    public string FullName { get; set; } = string.Empty;

    [RegularExpression(@"^0[0-9]{9}$",
        ErrorMessage = "Numărul de telefon trebuie să conțină 10 cifre și să înceapă cu 0.")]
    [Display(Name = "Telefon")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Selectați statusul confirmării.")]
    [StringLength(30)]
    [Display(Name = "Status confirmare")]
    public string ConfirmationStatus { get; set; } = "Neconfirmat";

    [Required(ErrorMessage = "Selectați tipul meniului.")]
    [StringLength(30)]
    [Display(Name = "Tip meniu")]
    public string MenuType { get; set; } = "Normal";

    [Required(ErrorMessage = "Selectați o nuntă.")]
    [Display(Name = "Nuntă")]
    public int? WeddingID { get; set; }

    public Wedding? Wedding { get; set; }

    [Display(Name = "Masă")]
    public int? WeddingTableID { get; set; }

    public WeddingTable? WeddingTable { get; set; }
}