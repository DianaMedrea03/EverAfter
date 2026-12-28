using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EverAfter.Web.Models;

namespace EverAfter.Web.Pages.LocationPages;

public class DetailsModel : PageModel
{
    private readonly EverAfterWebContext _context;
    public DetailsModel(EverAfterWebContext context)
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

        var location = await _context.Location.FirstOrDefaultAsync(m => m.ID == id);
        if (location is null)
        {
            return NotFound();
        }
        else
        {
            Location = location;
        }

        return Page();
    }
}
