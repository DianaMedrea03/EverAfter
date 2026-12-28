using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EverAfter.Web.Models;

namespace EverAfter.Web.Pages.LocationPages;

public class IndexModel : PageModel
{
    private readonly EverAfterWebContext _context;

    public IndexModel(EverAfterWebContext context)
    {
        _context = context;
    }

    public IList<Location> Location { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Location = await _context.Location.ToListAsync();
    }
}
