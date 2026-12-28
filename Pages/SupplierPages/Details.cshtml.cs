using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EverAfter.Web.Models;

namespace EverAfter.Web.Pages.SupplierPages;

public class DetailsModel : PageModel
{
    private readonly EverAfterWebContext _context;
    public DetailsModel(EverAfterWebContext context)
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

        var supplier = await _context.Supplier.FirstOrDefaultAsync(m => m.ID == id);
        if (supplier is null)
        {
            return NotFound();
        }
        else
        {
            Supplier = supplier;
        }

        return Page();
    }
}
