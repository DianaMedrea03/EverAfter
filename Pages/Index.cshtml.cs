using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using EverAfter.Web.Models;
using EverAfter.Web.Data;

namespace EverAfter.Web.Pages;

public class IndexModel : PageModel
{
    private readonly EverAfterWebContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public IndexModel(
        EverAfterWebContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public string FirstName { get; set; } = string.Empty;

    public int TotalWeddings { get; set; }

    public int TotalLocations { get; set; }

    public int TotalSuppliers { get; set; }

    public int TotalContracts { get; set; }

    public Wedding? MyWedding { get; set; }

    public int DaysRemaining { get; set; }

    public async Task OnGetAsync()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return;
            }

            FirstName = user.FirstName;

            if (User.IsInRole("Organizator"))
            {
                TotalWeddings = await _context.Wedding.CountAsync();

                TotalLocations = await _context.Location.CountAsync();

                TotalSuppliers = await _context.Supplier.CountAsync();

                TotalContracts = await _context.Contract.CountAsync();
            }
            else if (User.IsInRole("Miri"))
            {
                var today = DateTime.Today;

                MyWedding = await _context.Wedding
                    .Include(w => w.Location)
                    .AsNoTracking()
                    .Where(w => w.UserID == user.Id)
                    .OrderBy(w => w.WeddingDate < today)
                    .ThenBy(w => w.WeddingDate >= today
                        ? w.WeddingDate
                        : DateTime.MaxValue)
                    .ThenByDescending(w => w.WeddingDate)
                    .FirstOrDefaultAsync();

                if (MyWedding != null)
                {
                    DaysRemaining =
                        (MyWedding.WeddingDate.Date - today).Days;
                }
            }
        }
    }
}