using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EverAfter.Web.Models;

public class Wedding
{
    public int ID { get; set; }

    [Required(ErrorMessage = "Numele miresei este obligatoriu.")]
    [StringLength(100)]
    [Display(Name = "Numele miresei")]
    public string BrideName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Numele mirelui este obligatoriu.")]
    [StringLength(100)]
    [Display(Name = "Numele mirelui")]
    public string GroomName { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Data nunții")]
    public DateTime WeddingDate { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Range(1, 10000000,
        ErrorMessage = "Bugetul trebuie să fie pozitiv.")]
    [Display(Name = "Buget total")]
    public decimal Budget { get; set; }

    [Required(ErrorMessage = "Selectați o locație.")]
    [Display(Name = "Locație")]
    public int? LocationID { get; set; }

    public Location? Location { get; set; }

    [Display(Name = "Contul mirilor")]
    public string? UserID { get; set; }

    // Relația cu tabelul Contract
    public ICollection<Contract> Contracts { get; set; }
        = new List<Contract>();

    // Relația cu tabelul Guest
    public ICollection<Guest> Guests { get; set; }
        = new List<Guest>();

    // Relația cu tabelul WeddingTable
    public ICollection<WeddingTable> WeddingTables { get; set; }
        = new List<WeddingTable>();
}