using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EverAfter.Web.Models;

namespace EverAfter.Web.Pages.ContractPages;

public class IndexModel : PageModel
{
    private readonly EverAfterWebContext _context;

    public IndexModel(EverAfterWebContext context)
    {
        _context = context;
    }

    public IList<Contract> Contract { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Contract = await _context.Contract
            .Include(c => c.Wedding)
            .Include(c => c.Supplier)
            .OrderByDescending(c => c.ContractDate)
            .AsNoTracking()
            .ToListAsync();
    }
}