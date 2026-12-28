using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EverAfter.Web.Models;

namespace EverAfter.Web.Pages.SupplierPages;

public class CreateModel : PageModel
{
    private readonly EverAfterWebContext _context;

    public CreateModel(EverAfterWebContext context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public Supplier Supplier { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Supplier.Add(Supplier);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
