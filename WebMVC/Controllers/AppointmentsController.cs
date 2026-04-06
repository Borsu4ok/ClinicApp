using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using WebMVC.Infrastructure.models;

namespace WebMVC.Controllers;

public class AppointmentsController : Controller
{
    private readonly applicationdbcontext _context;

    public AppointmentsController(applicationdbcontext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var appointments = await _context.Appointments
            .Include(a => a.Doctor)
                .ThenInclude(d => d.IdNavigation)
            .Include(a => a.Patient)
                .ThenInclude(p => p.IdNavigation)
            .ToListAsync();

        return View(appointments);
    }

    public IActionResult Create(int? doctorId)
    {
        var doctors = _context.Doctors
            .Include(d => d.IdNavigation)
            .Select(d => new { d.Id, Name = d.IdNavigation.Name })
            .ToList();

        var patients = _context.Patients
            .Include(p => p.IdNavigation)
            .Select(p => new { p.Id, Name = p.IdNavigation.Name })
            .ToList();

        ViewData["Doctorid"] = new SelectList(doctors, "Id", "Name", doctorId);
        ViewData["Patientid"] = new SelectList(patients, "Id", "Name");

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> Create([Bind("Datetime,Durationminutes,Status,Patientid,Doctorid")] Appointment appointment)
    {
        ModelState.Remove("Doctor");
        ModelState.Remove("Patient");
        ModelState.Remove("Invoice");
        ModelState.Remove("Medicalrecord");

        if (ModelState.IsValid)
        {
            _context.Add(appointment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        var doctors = _context.Doctors.Include(d => d.IdNavigation).Select(d => new { d.Id, Name = d.IdNavigation.Name }).ToList();
        var patients = _context.Patients.Include(p => p.IdNavigation).Select(p => new { p.Id, Name = p.IdNavigation.Name }).ToList();

        ViewData["Doctorid"] = new SelectList(doctors, "Id", "Name", appointment.Doctorid);
        ViewData["Patientid"] = new SelectList(patients, "Id", "Name", appointment.Patientid);

        return View(appointment);
    }
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment == null) return NotFound();

        var doctors = _context.Doctors.Include(d => d.IdNavigation).Select(d => new { d.Id, Name = d.IdNavigation.Name }).ToList();
        var patients = _context.Patients.Include(p => p.IdNavigation).Select(p => new { p.Id, Name = p.IdNavigation.Name }).ToList();

        ViewData["Doctorid"] = new SelectList(doctors, "Id", "Name", appointment.Doctorid);
        ViewData["Patientid"] = new SelectList(patients, "Id", "Name", appointment.Patientid);

        return View(appointment);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Datetime,Durationminutes,Status,Patientid,Doctorid")] Appointment appointment)
    {
        if (id != appointment.Id) return NotFound();

        ModelState.Remove("Doctor");
        ModelState.Remove("Patient");
        ModelState.Remove("Invoice");
        ModelState.Remove("Medicalrecord");
        ModelState.Remove("Prescriptions");

        if (ModelState.IsValid)
        {
            _context.Update(appointment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        var doctors = _context.Doctors.Include(d => d.IdNavigation).Select(d => new { d.Id, Name = d.IdNavigation.Name }).ToList();
        var patients = _context.Patients.Include(p => p.IdNavigation).Select(p => new { p.Id, Name = p.IdNavigation.Name }).ToList();
        ViewData["Doctorid"] = new SelectList(doctors, "Id", "Name", appointment.Doctorid);
        ViewData["Patientid"] = new SelectList(patients, "Id", "Name", appointment.Patientid);

        return View(appointment);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var appointment = await _context.Appointments
            .Include(a => a.Doctor)
                .ThenInclude(d => d.IdNavigation)
            .Include(a => a.Patient)
                .ThenInclude(p => p.IdNavigation)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (appointment == null) return NotFound();

        return View(appointment);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment != null)
        {
            _context.Appointments.Remove(appointment);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}