using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using WebMVC.Infrastructure.models;

namespace WebMVC.Controllers;

public class PrescriptionsController : Controller
{
    private readonly applicationdbcontext _context;

    public PrescriptionsController(applicationdbcontext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var prescriptions = await _context.Prescriptions
            .Include(p => p.Appointment)
                .ThenInclude(a => a.Patient)
                    .ThenInclude(p => p.IdNavigation)
            .Include(p => p.Medication)
            .ToListAsync();

        return View(prescriptions);
    }

    public IActionResult Create()
    {
        var appointments = _context.Appointments
            .Include(a => a.Patient)
                .ThenInclude(p => p.IdNavigation)
            .Select(a => new { a.Id, Description = a.Datetime.ToString("g") + " - " + a.Patient.IdNavigation.Name })
            .ToList();

        ViewData["Appointmentid"] = new SelectList(appointments, "Id", "Description");
        ViewData["Medications"] = new MultiSelectList(_context.Medications, "Id", "Name");

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int Appointmentid, int[] selectedMedications, string Dosage)
    {
        if (selectedMedications == null || selectedMedications.Length == 0)
        {
            var appointments = _context.Appointments
                .Include(a => a.Patient)
                    .ThenInclude(p => p.IdNavigation)
                .Select(a => new { a.Id, Description = a.Datetime.ToString("g") + " - " + a.Patient.IdNavigation.Name })
                .ToList();

            ViewData["Appointmentid"] = new SelectList(appointments, "Id", "Description", Appointmentid);
            ViewData["Medications"] = new MultiSelectList(_context.Medications, "Id", "Name");
            ModelState.AddModelError(string.Empty, "You must select at least one medication.");
            return View();
        }

        foreach (var medId in selectedMedications)
        {
            var prescription = new Prescription
            {
                Appointmentid = Appointmentid,
                Medicationid = medId,
                Dosage = Dosage
            };
            _context.Prescriptions.Add(prescription);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var prescription = await _context.Prescriptions.FindAsync(id);
        if (prescription == null) return NotFound();

        var appointments = _context.Appointments
            .Include(a => a.Patient)
                .ThenInclude(p => p.IdNavigation)
            .Select(a => new { a.Id, Description = a.Datetime.ToString("g") + " - " + a.Patient.IdNavigation.Name })
            .ToList();

        ViewData["Appointmentid"] = new SelectList(appointments, "Id", "Description", prescription.Appointmentid);
        ViewData["Medicationid"] = new SelectList(_context.Medications, "Id", "Name", prescription.Medicationid);

        return View(prescription);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Appointmentid,Medicationid,Dosage")] Prescription prescription)
    {
        if (id != prescription.Id) return NotFound();

        ModelState.Remove("Appointment");
        ModelState.Remove("Medication");

        if (ModelState.IsValid)
        {
            _context.Update(prescription);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        var appointments = _context.Appointments
            .Include(a => a.Patient)
                .ThenInclude(p => p.IdNavigation)
            .Select(a => new { a.Id, Description = a.Datetime.ToString("g") + " - " + a.Patient.IdNavigation.Name })
            .ToList();

        ViewData["Appointmentid"] = new SelectList(appointments, "Id", "Description", prescription.Appointmentid);
        ViewData["Medicationid"] = new SelectList(_context.Medications, "Id", "Name", prescription.Medicationid);

        return View(prescription);
    }
}