using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EverAfter.Web.Models;

namespace EverAfter.Web.Pages.SupplierPages;

public class DeleteModel : PageModel
{
    private readonly EverAfterWebContext _context;

    public DeleteModel(EverAfterWebContext context)
    {
        _context = context;
    }

    public Supplier Supplier { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var supplier = await _context.Supplier
            .FirstOrDefaultAsync(s => s.ID == id);

        if (supplier is null)
        {
            return NotFound();
        }

        Supplier = supplier;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        // Ștergem furnizorul doar dacă nu are contracte asociate
        int deleted = await _context.Supplier
            .Where(s => s.ID == id && !s.Contracts.Any())
            .ExecuteDeleteAsync();

        if (deleted == 0)
        {
            var supplier = await _context.Supplier
                .FirstOrDefaultAsync(s => s.ID == id);

            if (supplier is null)
            {
                return NotFound();
            }

            Supplier = supplier;

            ModelState.AddModelError(string.Empty,
                "Acest furnizor nu poate fi șters deoarece are contracte asociate.");

            return Page();
        }

        return RedirectToPage("./Index");
    }
}