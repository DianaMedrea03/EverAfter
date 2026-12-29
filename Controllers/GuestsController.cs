using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using System.Data;
using EverAfter.Web.Models;
using EverAfter.Web.Data;

namespace EverAfter.Web.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Policy = "DoarMiriMobile")]
public class GuestsController : ControllerBase
{
    private readonly EverAfterWebContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public GuestsController(
        EverAfterWebContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Guest>>> GetGuests(
        int? weddingId = null)
    {
        var userId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var guests = _context.Guest
            .AsNoTracking()
            .Where(g => g.Wedding != null &&
                        g.Wedding.UserID == userId);

        if (weddingId.HasValue)
        {
            guests = guests.Where(g =>
                g.WeddingID == weddingId.Value);
        }

        return await guests
            .OrderBy(g => g.FullName)
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Guest>> GetGuest(int id)
    {
        var userId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var guest = await _context.Guest
            .AsNoTracking()
            .FirstOrDefaultAsync(g =>
                g.ID == id &&
                g.Wedding != null &&
                g.Wedding.UserID == userId);

        if (guest == null)
        {
            return NotFound();
        }

        return guest;
    }

    [HttpPost]
    public async Task<IActionResult> PostGuest(GuestInput input)
    {
        return await SaveGuestAsync(input, null);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutGuest(
        int id, GuestInput input)
    {
        return await SaveGuestAsync(input, id);
    }

    private async Task<IActionResult> SaveGuestAsync(
        GuestInput input, int? id)
    {
        var userId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            bool weddingExists = await _context.Wedding
                .AnyAsync(w =>
                    w.ID == input.WeddingID &&
                    w.UserID == userId);

            if (!weddingExists)
            {
                return NotFound(
                    "Nunta selectată nu a fost găsită.");
            }

            Guest guest;

            if (id.HasValue)
            {
                var existingGuest = await _context.Guest
                    .FirstOrDefaultAsync(g =>
                        g.ID == id.Value &&
                        g.WeddingID == input.WeddingID &&
                        g.Wedding != null &&
                        g.Wedding.UserID == userId);

                if (existingGuest == null)
                {
                    return NotFound(
                        "Invitatul nu a fost găsit.");
                }

                guest = existingGuest;
            }
            else
            {
                guest = new Guest();
            }

            if (input.WeddingTableID.HasValue)
            {
                var table = await _context.WeddingTable
                    .AsNoTracking()
                    .FirstOrDefaultAsync(t =>
                        t.ID == input.WeddingTableID &&
                        t.WeddingID == input.WeddingID);

                if (table == null)
                {
                    return BadRequest(
                        "Masa selectată nu aparține acestei nunți.");
                }

                var seatedGuests = _context.Guest
                    .Where(g =>
                        g.WeddingTableID == input.WeddingTableID);

                if (id.HasValue)
                {
                    seatedGuests = seatedGuests
                        .Where(g => g.ID != id.Value);
                }

                int occupiedSeats = await seatedGuests.CountAsync();

                if (occupiedSeats >= table.Capacity)
                {
                    return Conflict(
                        "Masa selectată nu mai are locuri disponibile.");
                }
            }

            guest.FullName = input.FullName.Trim();
            guest.Phone = input.Phone;
            guest.ConfirmationStatus = input.ConfirmationStatus;
            guest.MenuType = input.MenuType;
            guest.WeddingID = input.WeddingID;
            guest.WeddingTableID = input.WeddingTableID;

            if (!id.HasValue)
            {
                _context.Guest.Add(guest);
            }

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            if (id.HasValue)
            {
                return NoContent();
            }

            return CreatedAtAction(
                nameof(GetGuest),
                new { id = guest.ID },
                guest);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(
                "Invitatul a fost modificat între timp.");
        }
        catch (Exception ex)
            when (ex.GetBaseException() is SqlException
            { Number: 1205 })
        {
            return Conflict(
                "Datele au fost modificate simultan. Încercați din nou.");
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteGuest(int id)
    {
        var userId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        int deletedRows = await _context.Guest
            .Where(g =>
                g.ID == id &&
                g.Wedding != null &&
                g.Wedding.UserID == userId)
            .ExecuteDeleteAsync();

        if (deletedRows == 0)
        {
            return NotFound(
                "Invitatul nu a fost găsit.");
        }

        return NoContent();
    }
}

public class GuestInput
{
    [Required(ErrorMessage = "Numele invitatului este obligatoriu.")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [RegularExpression(@"^0[0-9]{9}$",
        ErrorMessage = "Numărul de telefon trebuie să conțină 10 cifre și să înceapă cu 0.")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Selectați statusul confirmării.")]
    [StringLength(30)]
    [AllowedValues("Confirmat", "Neconfirmat", "Refuzat",
        ErrorMessage = "Statusul confirmării nu este valid.")]
    public string ConfirmationStatus { get; set; } = "Neconfirmat";

    [Required(ErrorMessage = "Selectați tipul meniului.")]
    [StringLength(30)]
    [AllowedValues("Normal", "Vegetarian", "Copii",
        ErrorMessage = "Tipul meniului nu este valid.")]
    public string MenuType { get; set; } = "Normal";

    [Required(ErrorMessage = "Selectați o nuntă.")]
    public int? WeddingID { get; set; }

    public int? WeddingTableID { get; set; }
}