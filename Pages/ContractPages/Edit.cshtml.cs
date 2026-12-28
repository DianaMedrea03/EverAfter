using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EverAfter.Web.Models;

namespace EverAfter.Web.Pages.ContractPages;

public class EditModel : PageModel
{
    private readonly EverAfterWebContext _context;

    public EditModel(EverAfterWebContext context)
    {
        _context = context;
    }

    public Contract Contract { get; set; } = default!;

    private async Task LoadDropdownsAsync()
    {
        var weddings = await _context.Wedding
            .OrderBy(w => w.WeddingDate)
            .Select(w => new
            {
                w.ID,
                w.BrideName,
                w.GroomName,
                w.WeddingDate
            })
            .ToListAsync();

        var weddingList = weddings.Select(w => new
        {
            w.ID,
            FullName = w.BrideName + " & " + w.GroomName
                + " - " + w.WeddingDate.ToString("dd.MM.yyyy")
        });

        ViewData["WeddingID"] = new SelectList(
            weddingList, "ID", "FullName", Contract.WeddingID);

        var suppliers = await _context.Supplier
            .OrderBy(s => s.Name)
            .Select(s => new
            {
                s.ID,
                FullName = s.Name + " - " + s.Category
            })
            .ToListAsync();

        ViewData["SupplierID"] = new SelectList(
            suppliers, "ID", "FullName", Contract.SupplierID);
    }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var contract = await _context.Contract
            .FirstOrDefaultAsync(c => c.ID == id);

        if (contract is null)
        {
            return NotFound();
        }

        Contract = contract;

        await LoadDropdownsAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var contract = await _context.Contract
            .FirstOrDefaultAsync(c => c.ID == id);

        if (contract is null)
        {
            return NotFound();
        }

        Contract = contract;

        await TryUpdateModelAsync<Contract>(
            Contract,
            "Contract",
            c => c.WeddingID,
            c => c.SupplierID,
            c => c.ContractDate,
            c => c.TotalPrice,
            c => c.AdvancePayment,
            c => c.Status);

        // Validarea nunții și a datei contractului
        if (Contract.WeddingID.HasValue)
        {
            var wedding = await _context.Wedding
                .FindAsync(Contract.WeddingID.Value);

            if (wedding == null)
            {
                ModelState.AddModelError("Contract.WeddingID",
                    "Nunta selectată nu există.");
            }
            else if (Contract.ContractDate.Date >
                     wedding.WeddingDate.Date)
            {
                ModelState.AddModelError("Contract.ContractDate",
                    "Data contractului nu poate fi după data nunții.");
            }
        }

        // Validarea furnizorului
        if (Contract.SupplierID.HasValue)
        {
            bool supplierExists = await _context.Supplier
                .AnyAsync(s => s.ID == Contract.SupplierID);

            if (!supplierExists)
            {
                ModelState.AddModelError("Contract.SupplierID",
                    "Furnizorul selectat nu există.");
            }
        }

        // Validarea statusului
        if (Contract.Status != "Semnat" &&
            Contract.Status != "Finalizat" &&
            Contract.Status != "Anulat")
        {
            ModelState.AddModelError("Contract.Status",
                "Selectați un status valid.");
        }

        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync();
            return Page();
        }

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ContractExists(Contract.ID))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool ContractExists(int id)
    {
        return _context.Contract.Any(c => c.ID == id);
    }
}