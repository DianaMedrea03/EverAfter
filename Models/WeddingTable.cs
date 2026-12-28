using System.ComponentModel.DataAnnotations;

namespace EverAfter.Web.Models;

public class WeddingTable
{
    public int ID { get; set; }

    [Required(ErrorMessage = "Introduceți numărul mesei.")]
    [Range(1, 200,
        ErrorMessage = "Numărul mesei trebuie să fie între 1 și 200.")]
    [Display(Name = "Număr masă")]
    public int TableNumber { get; set; }

    [Required(ErrorMessage = "Introduceți capacitatea mesei.")]
    [Range(1, 30,
        ErrorMessage = "Capacitatea trebuie să fie între 1 și 30 de persoane.")]
    [Display(Name = "Număr de locuri")]
    public int Capacity { get; set; }

    [Required(ErrorMessage = "Selectați o nuntă.")]
    [Display(Name = "Nuntă")]
    public int? WeddingID { get; set; }

    public Wedding? Wedding { get; set; }

    // Relația One-to-Many cu Guest
    public ICollection<Guest> Guests { get; set; }
        = new List<Guest>();
}