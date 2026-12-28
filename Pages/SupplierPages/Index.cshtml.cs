using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EverAfter.Web.Models;

namespace EverAfter.Web.Pages.SupplierPages;

public class IndexModel : PageModel
{
    private readonly EverAfterWebContext _context;

    public IndexModel(EverAfterWebContext context)
    {
        _context = context;
    }

    public IList<Supplier> Supplier { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Supplier = await _context.Supplier.ToListAsync();
    }
}
