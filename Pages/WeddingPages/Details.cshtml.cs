using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using EverAfter.Web.Models;
using EverAfter.Web.Data;

namespace EverAfter.Web.Pages.WeddingPages;

public class DetailsModel : PageModel
{
    private readonly EverAfterWebContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public DetailsModel(
        EverAfterWebContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public Wedding Wedding { get; set; } = default!;

    public ApplicationUser? WeddingUser { get; set; }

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

        if (!string.IsNullOrEmpty(Wedding.UserID))
        {
            WeddingUser = await _userManager
                .FindByIdAsync(Wedding.UserID);
        }

        LocationPrice = Wedding.Location?.Price ?? 0;

        var activeContracts = Wedding.Contracts
            .Where(c => c.Status != "Anulat")
            .ToList();

        TotalContracts = activeContracts
            .Sum(c => c.TotalPrice);

        TotalAdvance = activeContracts
            .Sum(c => c.AdvancePayment);

        TotalExpenses = LocationPrice + TotalContracts;

        RemainingBudget = Wedding.Budget - TotalExpenses;

        TotalGuests = Wedding.Guests.Count;

        ConfirmedGuests = Wedding.Guests
            .Count(g => g.ConfirmationStatus == "Confirmat");

        PendingGuests = Wedding.Guests
            .Count(g => g.ConfirmationStatus == "Neconfirmat");

        TotalTables = Wedding.WeddingTables.Count;

        return Page();
    }
}