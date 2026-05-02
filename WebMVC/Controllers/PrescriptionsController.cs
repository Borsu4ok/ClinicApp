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
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int Appointmentid, string MedicationName, string Dosage)
    {
        if (string.IsNullOrWhiteSpace(MedicationName) || string.IsNullOrWhiteSpace(Dosage))
        {
            ModelState.AddModelError(string.Empty, "All fields are required.");
            var appointments = _context.Appointments.Include(a => a.Patient).ThenInclude(p => p.IdNavigation)
                .Select(a => new { a.Id, Description = a.Datetime.ToString("g") + " - " + a.Patient.IdNavigation.Name }).ToList();
            ViewData["Appointmentid"] = new SelectList(appointments, "Id", "Description", Appointmentid);
            return View();
        }

        var medication = await _context.Medications
            .FirstOrDefaultAsync(m => m.Name.ToLower() == MedicationName.ToLower());

        if (medication == null)
        {
            medication = new Medication { Name = MedicationName };
            _context.Medications.Add(medication);
            await _context.SaveChangesAsync();
        }

        var prescription = new Prescription
        {
            Appointmentid = Appointmentid,
            Medicationid = medication.Id,
            Dosage = Dosage
        };

        _context.Prescriptions.Add(prescription);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var prescription = await _context.Prescriptions
            .Include(p => p.Medication)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (prescription == null) return NotFound();

        var appointments = _context.Appointments
            .Include(a => a.Patient)
                .ThenInclude(p => p.IdNavigation)
            .Select(a => new { a.Id, Description = a.Datetime.ToString("g") + " - " + a.Patient.IdNavigation.Name })
            .ToList();

        ViewData["Appointmentid"] = new SelectList(appointments, "Id", "Description", prescription.Appointmentid);
        ViewData["MedicationName"] = prescription.Medication.Name;

        return View(prescription);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, int Appointmentid, string MedicationName, string Dosage)
    {
        var prescription = await _context.Prescriptions.FindAsync(id);
        if (prescription == null) return NotFound();

        if (string.IsNullOrWhiteSpace(MedicationName) || string.IsNullOrWhiteSpace(Dosage))
        {
            ModelState.AddModelError(string.Empty, "All fields are required.");
            var appointments = _context.Appointments.Include(a => a.Patient).ThenInclude(p => p.IdNavigation)
                .Select(a => new { a.Id, Description = a.Datetime.ToString("g") + " - " + a.Patient.IdNavigation.Name }).ToList();
            ViewData["Appointmentid"] = new SelectList(appointments, "Id", "Description", Appointmentid);
            ViewData["MedicationName"] = MedicationName;
            return View(prescription);
        }

        var medication = await _context.Medications
            .FirstOrDefaultAsync(m => m.Name.ToLower() == MedicationName.ToLower());

        if (medication == null)
        {
            medication = new Medication { Name = MedicationName };
            _context.Medications.Add(medication);
            await _context.SaveChangesAsync();
        }

        prescription.Appointmentid = Appointmentid;
        prescription.Medicationid = medication.Id;
        prescription.Dosage = Dosage;

        _context.Update(prescription);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var prescription = await _context.Prescriptions
            .Include(p => p.Appointment)
                .ThenInclude(a => a.Patient)
                    .ThenInclude(p => p.IdNavigation)
            .Include(p => p.Medication)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (prescription == null) return NotFound();

        return View(prescription);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var prescription = await _context.Prescriptions.FindAsync(id);
        if (prescription != null)
        {
            _context.Prescriptions.Remove(prescription);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}