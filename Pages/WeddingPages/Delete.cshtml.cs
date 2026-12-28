using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EverAfter.Web.Models;

namespace EverAfter.Web.Pages.WeddingPages;

public class DeleteModel : PageModel
{
    private readonly EverAfterWebContext _context;

    public DeleteModel(EverAfterWebContext context)
    {
        _context = context;
    }

    public Wedding Wedding { get; set; } = default!;

    public bool HasRelatedData { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var wedding = await _context.Wedding
            .Include(w => w.Location)
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.ID == id);

        if (wedding is null)
        {
            return NotFound();
        }

        Wedding = wedding;

        // Verificăm dacă nunta are date asociate
        HasRelatedData = await _context.Wedding
            .AnyAsync(w => w.ID == id &&
                (w.Contracts.Any() ||
                 w.Guests.Any() ||
                 w.WeddingTables.Any()));

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        // Permitem ștergerea doar dacă nunta
        // nu are contracte, invitați sau mese
        int deleted = await _context.Wedding
            .Where(w => w.ID == id &&
                !w.Contracts.Any() &&
                !w.Guests.Any() &&
                !w.WeddingTables.Any())
            .ExecuteDeleteAsync();

        if (deleted == 0)
        {
            return await OnGetAsync(id);
        }

        return RedirectToPage("./Index");
    }
}