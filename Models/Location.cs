using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EverAfter.Web.Models;

public class Location
{
    public int ID { get; set; }

    [Required(ErrorMessage = "Denumirea locației este obligatorie.")]
    [StringLength(100)]
    [Display(Name = "Denumire locație")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Adresa este obligatorie.")]
    [StringLength(200)]
    [Display(Name = "Adresă")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Orașul este obligatoriu.")]
    [StringLength(50)]
    [Display(Name = "Oraș")]
    public string City { get; set; } = string.Empty;

    [Range(1, 2000, ErrorMessage = "Capacitatea trebuie să fie între 1 și 2000 de persoane.")]
    [Display(Name = "Capacitate")]
    public int Capacity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, 10000000, ErrorMessage = "Prețul nu poate fi negativ.")]
    [Display(Name = "Preț închiriere")]
    public decimal Price { get; set; }

    // Relația One-to-Many cu Wedding
    public ICollection<Wedding> Weddings { get; set; } = new List<Wedding>();
}