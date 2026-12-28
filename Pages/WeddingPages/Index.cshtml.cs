using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EverAfter.Web.Models;

namespace EverAfter.Web.Pages.WeddingPages;

public class IndexModel : PageModel
{
    private readonly EverAfterWebContext _context;

    public IndexModel(EverAfterWebContext context)
    {
        _context = context;
    }

    public IList<Wedding> Wedding { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Wedding = await _context.Wedding
            .Include(w => w.Location)
            .OrderBy(w => w.WeddingDate)
            .AsNoTracking()
            .ToListAsync();
    }
}