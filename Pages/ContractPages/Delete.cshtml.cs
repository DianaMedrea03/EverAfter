using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EverAfter.Web.Models;

namespace EverAfter.Web.Pages.ContractPages;

public class DeleteModel : PageModel
{
    private readonly EverAfterWebContext _context;

    public DeleteModel(EverAfterWebContext context)
    {
        _context = context;
    }

    public Contract Contract { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var contract = await _context.Contract
            .Include(c => c.Wedding)
            .Include(c => c.Supplier)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.ID == id);

        if (contract is null)
        {
            return NotFound();
        }

        Contract = contract;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var contract = await _context.Contract.FindAsync(id);

        if (contract != null)
        {
            _context.Contract.Remove(contract);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}