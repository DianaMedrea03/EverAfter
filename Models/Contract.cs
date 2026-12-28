using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EverAfter.Web.Models;

public class Contract : IValidatableObject
{
    public int ID { get; set; }

    [Required(ErrorMessage = "Selectați o nuntă.")]
    [Display(Name = "Nuntă")]
    public int? WeddingID { get; set; }

    public Wedding? Wedding { get; set; }

    [Required(ErrorMessage = "Selectați un furnizor.")]
    [Display(Name = "Furnizor")]
    public int? SupplierID { get; set; }

    public Supplier? Supplier { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Data contractului")]
    public DateTime ContractDate { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Range(1, 10000000,
        ErrorMessage = "Valoarea contractului trebuie să fie pozitivă.")]
    [Display(Name = "Valoare contract")]
    public decimal TotalPrice { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, 10000000,
        ErrorMessage = "Avansul nu poate fi negativ.")]
    [Display(Name = "Avans plătit")]
    public decimal AdvancePayment { get; set; }

    [Required(ErrorMessage = "Selectați statusul contractului.")]
    [StringLength(30)]
    [Display(Name = "Status contract")]
    public string Status { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (AdvancePayment > TotalPrice)
        {
            yield return new ValidationResult(
                "Avansul nu poate depăși valoarea contractului.",
                new[] { nameof(AdvancePayment) });
        }
    }
}