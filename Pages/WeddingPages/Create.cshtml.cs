using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using EverAfter.Web.Models;

namespace EverAfter.Web.Pages.WeddingPages;

public class CreateModel : PageModel
{
    private readonly EverAfterWebContext _context;

    public CreateModel(EverAfterWebContext context)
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
            locations, "ID", "Name", Wedding?.LocationID);
    }

    public async Task<IActionResult> OnGetAsync()
    {
        await LoadLocationsAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Wedding = new Wedding();

        // Preluarea câmpurilor permise din formular
        await TryUpdateModelAsync<Wedding>(
            Wedding,
            "Wedding",
            w => w.BrideName,
            w => w.GroomName,
            w => w.WeddingDate,
            w => w.Budget,
            w => w.LocationID);

        // Validarea datei nunții
        if (Wedding.WeddingDate.Date <= DateTime.Today)
        {
            ModelState.AddModelError("Wedding.WeddingDate",
                "Data nunții trebuie să fie în viitor.");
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
        if (ModelState.IsValid)
        {
            bool locationReserved = await _context.Wedding
                .AnyAsync(w =>
                    w.LocationID == Wedding.LocationID &&
                    w.WeddingDate == Wedding.WeddingDate.Date);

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

        _context.Wedding.Add(Wedding);

        try
        {
            await _context.SaveChangesAsync();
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
}