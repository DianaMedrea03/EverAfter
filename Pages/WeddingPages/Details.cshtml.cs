using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EverAfter.Web.Models;

namespace EverAfter.Web.Pages.WeddingPages;

public class DetailsModel : PageModel
{
    private readonly EverAfterWebContext _context;

    public DetailsModel(EverAfterWebContext context)
    {
        _context = context;
    }

    public Wedding Wedding { get; set; } = default!;

    public decimal LocationPrice { get; set; }

    public decimal TotalContracts { get; set; }

    public decimal TotalAdvance { get; set; }

    public decimal TotalExpenses { get; set; }

    public decimal RemainingBudget { get; set; }

    public int TotalGuests { get; set; }

    public int ConfirmedGuests { get; set; }

    public int PendingGuests { get; set; }

    public int TotalTables { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var wedding = await _context.Wedding
            .Include(w => w.Location)
            .Include(w => w.Contracts)
            .Include(w => w.Guests)
            .Include(w => w.WeddingTables)
            .AsSplitQuery()
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.ID == id);

        if (wedding is null)
        {
            return NotFound();
        }

        Wedding = wedding;

        // Costul locației
        LocationPrice = Wedding.Location?.Price ?? 0;

        // Excludem contractele anulate
        var activeContracts = Wedding.Contracts
            .Where(c => c.Status != "Anulat")
            .ToList();

        TotalContracts = activeContracts
            .Sum(c => c.TotalPrice);

        TotalAdvance = activeContracts
            .Sum(c => c.AdvancePayment);

        // Calcularea bugetului
        TotalExpenses = LocationPrice + TotalContracts;

        RemainingBudget = Wedding.Budget - TotalExpenses;

        // Statistici invitați
        TotalGuests = Wedding.Guests.Count;

        ConfirmedGuests = Wedding.Guests
            .Count(g => g.ConfirmationStatus == "Confirmat");

        PendingGuests = Wedding.Guests
            .Count(g => g.ConfirmationStatus == "Neconfirmat");

        TotalTables = Wedding.WeddingTables.Count;

        return Page();
    }
}