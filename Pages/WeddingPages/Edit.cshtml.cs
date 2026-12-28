using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using EverAfter.Web.Models;

namespace EverAfter.Web.Pages.WeddingPages;

public class EditModel : PageModel
{
    private readonly EverAfterWebContext _context;

    public EditModel(EverAfterWebContext context)
    {
        _context = context;
    }

    public Wedding Wedding { get; set; } = default!;

    // Încărcarea locațiilor din baza de date
    private async Task LoadLocationsAsync()
    {
        var locations = await _context.Location
            .OrderBy(l => l.Name)
            .ToListAsync();

        ViewData["LocationID"] = new SelectList(
            locations, "ID", "Name", Wedding.LocationID);
    }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var wedding = await _context.Wedding
            .FirstOrDefaultAsync(w => w.ID == id);

        if (wedding is null)
        {
            return NotFound();
        }

        Wedding = wedding;

        await LoadLocationsAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var wedding = await _context.Wedding
            .FirstOrDefaultAsync(w => w.ID == id);

        if (wedding is null)
        {
            return NotFound();
        }

        Wedding = wedding;

        var originalDate = Wedding.WeddingDate.Date;

        // Actualizarea câmpurilor permise
        await TryUpdateModelAsync<Wedding>(
            Wedding,
            "Wedding",
            w => w.BrideName,
            w => w.GroomName,
            w => w.WeddingDate,
            w => w.Budget,
            w => w.LocationID);

        // Validarea datei nunții
        if (Wedding.WeddingDate.Date != originalDate &&
            Wedding.WeddingDate.Date <= DateTime.Today)
        {
            ModelState.AddModelError("Wedding.WeddingDate",
                "Noua dată a nunții trebuie să fie în viitor.");
        }

        // Verificarea locației selectate
        if (Wedding.LocationID.HasValue)
        {
            bool locationExists = await _context.Location
                .AnyAsync(l => l.ID == Wedding.LocationID);

            if (!locationExists)
            {
                ModelState.AddModelError("Wedding.LocationID",
                    "Locația selectată nu există.");
            }
        }

        // Verificarea disponibilității locației
        // Excludem nunta pe care o modificăm
        if (ModelState.IsValid)
        {
            bool locationReserved = await _context.Wedding
                .AnyAsync(w =>
                    w.LocationID == Wedding.LocationID &&
                    w.WeddingDate == Wedding.WeddingDate.Date &&
                    w.ID != Wedding.ID);

            if (locationReserved)
            {
                ModelState.AddModelError("Wedding.LocationID",
                    "Această locație este deja rezervată pentru data selectată.");
            }
        }

        if (!ModelState.IsValid)
        {
            await LoadLocationsAsync();
            return Page();
        }

        Wedding.WeddingDate = Wedding.WeddingDate.Date;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!WeddingExists(Wedding.ID))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException
            { Number: 2601 or 2627 })
        {
            ModelState.AddModelError("Wedding.LocationID",
                "Această locație este deja rezervată pentru data selectată.");

            await LoadLocationsAsync();
            return Page();
        }

        return RedirectToPage("./Index");
    }

    private bool WeddingExists(int id)
    {
        return _context.Wedding.Any(w => w.ID == id);
    }
}