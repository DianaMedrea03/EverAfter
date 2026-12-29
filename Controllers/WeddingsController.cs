using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using EverAfter.Web.Models;
using EverAfter.Web.Data;

namespace EverAfter.Web.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Policy = "DoarMiriMobile")]
public class WeddingsController : ControllerBase
{
    private readonly EverAfterWebContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public WeddingsController(
        EverAfterWebContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Wedding>>> GetWeddings()
    {
        var userId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        return await _context.Wedding
            .AsNoTracking()
            .Where(w => w.UserID == userId)
            .OrderBy(w => w.WeddingDate)
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Wedding>> GetWedding(int id)
    {
        var userId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var wedding = await _context.Wedding
            .AsNoTracking()
            .FirstOrDefaultAsync(w =>
                w.ID == id && w.UserID == userId);

        if (wedding == null)
        {
            return NotFound();
        }

        return wedding;
    }

    [HttpPost]
    public async Task<ActionResult<Wedding>> PostWedding(
        WeddingInput input)
    {
        var userId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        if (input.WeddingDate.Date <= DateTime.Today)
        {
            return BadRequest(
                "Data nunții trebuie să fie în viitor.");
        }

        bool locationExists = await _context.Location
            .AnyAsync(l => l.ID == input.LocationID);

        if (!locationExists)
        {
            return BadRequest("Locația selectată nu există.");
        }

        bool locationReserved = await _context.Wedding
            .AnyAsync(w =>
                w.LocationID == input.LocationID &&
                w.WeddingDate == input.WeddingDate.Date);

        if (locationReserved)
        {
            return Conflict(
                "Locația este deja rezervată pentru data selectată.");
        }

        var wedding = new Wedding
        {
            BrideName = input.BrideName.Trim(),
            GroomName = input.GroomName.Trim(),
            WeddingDate = input.WeddingDate.Date,
            Budget = input.Budget,
            LocationID = input.LocationID,
            UserID = userId
        };

        _context.Wedding.Add(wedding);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException
            { Number: 2601 or 2627 })
        {
            return Conflict(
                "Locația este deja rezervată pentru data selectată.");
        }

        return CreatedAtAction(
            nameof(GetWedding),
            new { id = wedding.ID },
            wedding);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutWedding(
        int id, WeddingInput input)
    {
        var userId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var wedding = await _context.Wedding
            .AsNoTracking()
            .FirstOrDefaultAsync(w =>
                w.ID == id && w.UserID == userId);

        if (wedding == null)
        {
            return NotFound();
        }

        if (input.WeddingDate.Date != wedding.WeddingDate.Date &&
            input.WeddingDate.Date <= DateTime.Today)
        {
            return BadRequest(
                "Noua dată a nunții trebuie să fie în viitor.");
        }

        bool locationExists = await _context.Location
            .AnyAsync(l => l.ID == input.LocationID);

        if (!locationExists)
        {
            return BadRequest("Locația selectată nu există.");
        }

        bool locationReserved = await _context.Wedding
            .AnyAsync(w =>
                w.ID != id &&
                w.LocationID == input.LocationID &&
                w.WeddingDate == input.WeddingDate.Date);

        if (locationReserved)
        {
            return Conflict(
                "Locația este deja rezervată pentru data selectată.");
        }

        try
        {
            int updatedRows = await _context.Wedding
                .Where(w => w.ID == id && w.UserID == userId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(w => w.BrideName,
                        input.BrideName.Trim())
                    .SetProperty(w => w.GroomName,
                        input.GroomName.Trim())
                    .SetProperty(w => w.WeddingDate,
                        input.WeddingDate.Date)
                    .SetProperty(w => w.Budget,
                        input.Budget)
                    .SetProperty(w => w.LocationID,
                        input.LocationID));

            if (updatedRows == 0)
            {
                return NotFound();
            }
        }
        catch (SqlException ex)
            when (ex.Number == 2601 || ex.Number == 2627)
        {
            return Conflict(
                "Locația este deja rezervată pentru data selectată.");
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteWedding(int id)
    {
        var userId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var wedding = await _context.Wedding
            .AsNoTracking()
            .FirstOrDefaultAsync(w =>
                w.ID == id && w.UserID == userId);

        if (wedding == null)
        {
            return NotFound();
        }

        int deletedRows = await _context.Wedding
            .Where(w =>
                w.ID == id &&
                w.UserID == userId &&
                !w.Contracts.Any() &&
                !w.Guests.Any() &&
                !w.WeddingTables.Any())
            .ExecuteDeleteAsync();

        if (deletedRows == 0)
        {
            return Conflict(
                "Nunta nu poate fi ștearsă deoarece are contracte, invitați sau mese asociate ori a fost modificată.");
        }

        return NoContent();
    }
}

public class WeddingInput
{
    [Required(ErrorMessage = "Numele miresei este obligatoriu.")]
    [StringLength(100)]
    public string BrideName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Numele mirelui este obligatoriu.")]
    [StringLength(100)]
    public string GroomName { get; set; } = string.Empty;

    [Required]
    public DateTime WeddingDate { get; set; }

    [Range(1, 10000000,
        ErrorMessage = "Bugetul trebuie să fie pozitiv.")]
    public decimal Budget { get; set; }

    [Required(ErrorMessage = "Selectați o locație.")]
    public int? LocationID { get; set; }
}