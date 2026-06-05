using DestekTalepSistemi.Data;
using DestekTalepSistemi.Models;
using DestekTalepSistemi.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DestekTalepSistemi.Controllers;

[Authorize]
public class TicketsController : Controller
{
    private readonly AppDbContext _db;

    public TicketsController(AppDbContext db)
    {
        _db = db;
    }

    private int CurrentUserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    private bool IsSupport => User.IsInRole("Destek");

    // Liste + LINQ ile filtreleme (rol bazli gorunum)
    public async Task<IActionResult> Index(TicketStatus? status)
    {
        IQueryable<Ticket> query = _db.Tickets
            .Include(t => t.CreatedBy)
            .Include(t => t.AssignedTo);

        // Musteri sadece kendi taleplerini gorur
        if (!IsSupport)
        {
            int me = CurrentUserId;
            query = query.Where(t => t.CreatedById == me);
        }

        // Duruma gore filtre (orn: sadece acik talepler)
        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        var tickets = await query
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        var vm = new TicketListViewModel
        {
            Tickets = tickets,
            StatusFilter = status,
            IsSupport = IsSupport
        };

        return View(vm);
    }

    [HttpGet]
    [Authorize(Roles = "Musteri")]
    public IActionResult Create() => View(new TicketCreateViewModel());

    [HttpPost]
    [Authorize(Roles = "Musteri")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TicketCreateViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var ticket = new Ticket
        {
            Title = model.Title.Trim(),
            Description = model.Description.Trim(),
            Status = TicketStatus.Acik,
            CreatedById = CurrentUserId,
            CreatedAt = DateTime.Now
        };

        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync();

        TempData["Mesaj"] = "Destek talebiniz oluşturuldu.";
        return RedirectToAction(nameof(Details), new { id = ticket.Id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var ticket = await _db.Tickets
            .Include(t => t.CreatedBy)
            .Include(t => t.AssignedTo)
            .Include(t => t.Replies).ThenInclude(r => r.Author)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
            return NotFound();

        // Musteri baskasinin talebini goremez
        if (!IsSupport && ticket.CreatedById != CurrentUserId)
            return Forbid();

        var vm = new TicketDetailsViewModel
        {
            Ticket = ticket,
            IsSupport = IsSupport
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReply(int id, string replyMessage)
    {
        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == id);
        if (ticket == null)
            return NotFound();

        if (!IsSupport && ticket.CreatedById != CurrentUserId)
            return Forbid();

        if (string.IsNullOrWhiteSpace(replyMessage))
        {
            TempData["Hata"] = "Mesaj boş olamaz.";
            return RedirectToAction(nameof(Details), new { id });
        }

        _db.TicketReplies.Add(new TicketReply
        {
            TicketId = id,
            AuthorId = CurrentUserId,
            Message = replyMessage.Trim(),
            CreatedAt = DateTime.Now
        });

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [Authorize(Roles = "Destek")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignToMe(int id)
    {
        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == id);
        if (ticket == null)
            return NotFound();

        ticket.AssignedToId = CurrentUserId;
        await _db.SaveChangesAsync();

        TempData["Mesaj"] = "Talebi üstlendiniz.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [Authorize(Roles = "Destek")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, TicketStatus status)
    {
        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == id);
        if (ticket == null)
            return NotFound();

        ticket.Status = status;
        await _db.SaveChangesAsync();

        TempData["Mesaj"] = "Talep durumu güncellendi.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
