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
public class WeddingTablesController : ControllerBase
{
    private readonly EverAfterWebContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public WeddingTablesController(
        EverAfterWebContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    private IQueryable<WeddingTableDetails> GetUserTables(
        string userId)
    {
        return _context.WeddingTable
            .AsNoTracking()
            .Where(t => t.Wedding != null &&
                        t.Wedding.UserID == userId)
            .Select(t => new WeddingTableDetails
            {
                ID = t.ID,
                TableNumber = t.TableNumber,
                Capacity = t.Capacity,
                WeddingID = t.WeddingID,
                OccupiedSeats = t.Guests.Count()
            });
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<WeddingTableDetails>>>
        GetWeddingTables(int? weddingId = null)
    {
        var userId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var tables = GetUserTables(userId);

        if (weddingId.HasValue)
        {
            tables = tables.Where(t =>
                t.WeddingID == weddingId.Value);
        }

        return await tables
            .OrderBy(t => t.TableNumber)
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<WeddingTableDetails>>
        GetWeddingTable(int id)
    {
        var userId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var table = await GetUserTables(userId)
            .FirstOrDefaultAsync(t => t.ID == id);

        if (table == null)
        {
            return NotFound("Masa nu a fost găsită.");
        }

        return table;
    }

    [HttpPost]
    public async Task<IActionResult> PostWeddingTable(
        WeddingTableInput input)
    {
        return await SaveWeddingTableAsync(input, null);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutWeddingTable(
        int id, WeddingTableInput input)
    {
        return await SaveWeddingTableAsync(input, id);
    }

    private async Task<IActionResult> SaveWeddingTableAsync(
        WeddingTableInput input, int? id)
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

            WeddingTable table;

            if (id.HasValue)
            {
                var existingTable = await _context.WeddingTable
                    .FirstOrDefaultAsync(t =>
                        t.ID == id.Value &&
                        t.WeddingID == input.WeddingID &&
                        t.Wedding != null &&
                        t.Wedding.UserID == userId);

                if (existingTable == null)
                {
                    return NotFound(
                        "Masa nu a fost găsită.");
                }

                table = existingTable;

                int occupiedSeats = await _context.Guest
                    .CountAsync(g =>
                        g.WeddingTableID == table.ID);

                if (input.Capacity < occupiedSeats)
                {
                    return BadRequest(
                        $"Masa are deja {occupiedSeats} invitați repartizați. Capacitatea nu poate fi mai mică.");
                }
            }
            else
            {
                table = new WeddingTable();
            }

            var duplicateTables = _context.WeddingTable
                .Where(t =>
                    t.WeddingID == input.WeddingID &&
                    t.TableNumber == input.TableNumber);

            if (id.HasValue)
            {
                duplicateTables = duplicateTables
                    .Where(t => t.ID != id.Value);
            }

            if (await duplicateTables.AnyAsync())
            {
                return Conflict(
                    "Există deja o masă cu acest număr la nunta selectată.");
            }

            table.TableNumber = input.TableNumber;
            table.Capacity = input.Capacity;
            table.WeddingID = input.WeddingID;

            if (!id.HasValue)
            {
                _context.WeddingTable.Add(table);
            }

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            if (id.HasValue)
            {
                return NoContent();
            }

            var result = new WeddingTableDetails
            {
                ID = table.ID,
                TableNumber = table.TableNumber,
                Capacity = table.Capacity,
                WeddingID = table.WeddingID,
                OccupiedSeats = 0
            };

            return CreatedAtAction(
                nameof(GetWeddingTable),
                new { id = table.ID },
                result);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(
                "Masa a fost modificată între timp.");
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException
            { Number: 2601 or 2627 })
        {
            return Conflict(
                "Există deja o masă cu acest număr la nunta selectată.");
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
    public async Task<IActionResult> DeleteWeddingTable(int id)
    {
        var userId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var table = await _context.WeddingTable
            .AsNoTracking()
            .FirstOrDefaultAsync(t =>
                t.ID == id &&
                t.Wedding != null &&
                t.Wedding.UserID == userId);

        if (table == null)
        {
            return NotFound(
                "Masa nu a fost găsită.");
        }

        try
        {
            int deletedRows = await _context.WeddingTable
                .Where(t =>
                    t.ID == id &&
                    t.Wedding != null &&
                    t.Wedding.UserID == userId &&
                    !t.Guests.Any())
                .ExecuteDeleteAsync();

            if (deletedRows == 0)
            {
                return Conflict(
                    "Masa nu poate fi ștearsă deoarece are invitați repartizați sau a fost modificată între timp.");
            }
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return Conflict(
                "Masa are invitați repartizați și nu poate fi ștearsă.");
        }

        return NoContent();
    }
}

public class WeddingTableInput
{
    [Required(ErrorMessage = "Introduceți numărul mesei.")]
    [Range(1, 200,
        ErrorMessage = "Numărul mesei trebuie să fie între 1 și 200.")]
    public int TableNumber { get; set; }

    [Required(ErrorMessage = "Introduceți capacitatea mesei.")]
    [Range(1, 30,
        ErrorMessage = "Capacitatea trebuie să fie între 1 și 30 de persoane.")]
    public int Capacity { get; set; }

    [Required(ErrorMessage = "Selectați o nuntă.")]
    public int? WeddingID { get; set; }
}

public class WeddingTableDetails
{
    public int ID { get; set; }

    public int TableNumber { get; set; }

    public int Capacity { get; set; }

    public int? WeddingID { get; set; }

    public int OccupiedSeats { get; set; }

    public int AvailableSeats => Capacity - OccupiedSeats;
}