using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using WebMVC.Infrastructure.models;

namespace WebMVC.Controllers;

public class InvoicesController : Controller
{
    private readonly applicationdbcontext _context;

    public InvoicesController(applicationdbcontext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var invoices = await _context.Invoices
            .Include(i => i.Appointment)
                .ThenInclude(a => a.Patient)
                    .ThenInclude(p => p.IdNavigation)
            .ToListAsync();

        return View(invoices);
    }

    public IActionResult Create()
    {
        var appointments = _context.Appointments
            .Include(a => a.Patient)
                .ThenInclude(p => p.IdNavigation)
            .Where(a => a.Invoice == null)
            .Select(a => new { a.Id, Description = a.Datetime.ToString("g") + " - " + a.Patient.IdNavigation.Name })
            .ToList();

        ViewData["Appointmentid"] = new SelectList(appointments, "Id", "Description");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Amount,Paymentstatus,Appointmentid")] Invoice invoice)
    {
        ModelState.Remove("Appointment");
        if (ModelState.IsValid)
        {
            _context.Add(invoice);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(invoice);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var invoice = await _context.Invoices.FindAsync(id);
        if (invoice == null) return NotFound();

        var appointments = _context.Appointments
            .Include(a => a.Patient)
                .ThenInclude(p => p.IdNavigation)
            .Select(a => new { a.Id, Description = a.Datetime.ToString("g") + " - " + a.Patient.IdNavigation.Name })
            .ToList();

        ViewData["Appointmentid"] = new SelectList(appointments, "Id", "Description", invoice.Appointmentid);
        return View(invoice);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Amount,Paymentstatus,Appointmentid")] Invoice invoice)
    {
        if (id != invoice.Id) return NotFound();
        ModelState.Remove("Appointment");
        if (ModelState.IsValid)
        {
            _context.Update(invoice);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(invoice);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Pay(int id)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Appointment)
                .ThenInclude(a => a.Patient)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (invoice == null || invoice.Paymentstatus == "Paid") return NotFound();

        if (invoice.Appointment.Patient.Balance < invoice.Amount)
        {
            TempData["Error"] = "Insufficient funds on patient balance.";
            return RedirectToAction(nameof(Index));
        }

        invoice.Appointment.Patient.Balance -= invoice.Amount;
        invoice.Paymentstatus = "Paid";

        var payment = new Payment
        {
            Paymentdate = DateTime.Now,
            Amount = invoice.Amount,
            Status = "Completed",
            Invoiceid = invoice.Id
        };

        _context.Payments.Add(payment);
        _context.Update(invoice);
        _context.Update(invoice.Appointment.Patient);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var invoice = await _context.Invoices
            .Include(i => i.Appointment)
                .ThenInclude(a => a.Patient)
                    .ThenInclude(p => p.IdNavigation)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (invoice == null) return NotFound();
        return View(invoice);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var invoice = await _context.Invoices.FindAsync(id);
        if (invoice != null)
        {
            var relatedPayments = _context.Payments.Where(p => p.Invoiceid == id).ToList();
            if (relatedPayments.Any()) _context.Payments.RemoveRange(relatedPayments);
            _context.Invoices.Remove(invoice);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}