using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EverAfter.Web.Models;

namespace EverAfter.Web.Pages.LocationPages;

public class DeleteModel : PageModel
{
    private readonly EverAfterWebContext _context;

    public DeleteModel(EverAfterWebContext context)
    {
        _context = context;
    }

    public Location Location { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var location = await _context.Location
            .FirstOrDefaultAsync(m => m.ID == id);

        if (location is null)
        {
            return NotFound();
        }

        Location = location;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        // Ștergem locația doar dacă nu are nunți asociate
        int deleted = await _context.Location
            .Where(l => l.ID == id && !l.Weddings.Any())
            .ExecuteDeleteAsync();

        if (deleted == 0)
        {
            var location = await _context.Location
                .FirstOrDefaultAsync(l => l.ID == id);

            if (location is null)
            {
                return NotFound();
            }

            Location = location;

            ModelState.AddModelError(string.Empty,
                "Această locație nu poate fi ștearsă deoarece are nunți asociate.");

            return Page();
        }

        return RedirectToPage("./Index");
    }
}