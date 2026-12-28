using System.ComponentModel.DataAnnotations;

namespace EverAfter.Web.Models;

public class Supplier
{
    public int ID { get; set; }

    [Required(ErrorMessage = "Numele furnizorului este obligatoriu.")]
    [StringLength(100)]
    [Display(Name = "Nume furnizor")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Categoria este obligatorie.")]
    [StringLength(50)]
    [Display(Name = "Categorie")]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "Numărul de telefon este obligatoriu.")]
    [RegularExpression(@"^0[0-9]{9}$",
        ErrorMessage = "Numărul de telefon trebuie să conțină 10 cifre și să înceapă cu 0.")]
    [Display(Name = "Telefon")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Adresa de email este obligatorie.")]
    [EmailAddress(ErrorMessage = "Introduceți o adresă de email validă.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    // Relația One-to-Many cu Contract
    public ICollection<Contract> Contracts { get; set; }
        = new List<Contract>();
}