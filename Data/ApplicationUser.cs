using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace EverAfter.Web.Data;

public class ApplicationUser : IdentityUser
{
    [Required(ErrorMessage = "Introduceți prenumele.")]
    [StringLength(50)]
    [Display(Name = "Prenume")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Introduceți numele.")]
    [StringLength(50)]
    [Display(Name = "Nume")]
    public string LastName { get; set; } = string.Empty;
}