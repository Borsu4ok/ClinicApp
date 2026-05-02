using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WebMVC.Infrastructure.models;
using WebMVC.Infrastructure.Services;

namespace WebMVC.Controllers;

[Authorize]
public class AppointmentsController : Controller
{
    private readonly applicationdbcontext _context;
    private readonly IDataPortServiceFactory<Appointment> _dataPortServiceFactory;
    private readonly UserManager<User> _userManager;

    public AppointmentsController(applicationdbcontext context, IDataPortServiceFactory<Appointment> dataPortServiceFactory, UserManager<User> userManager)
    {
        _context = context;
        _dataPortServiceFactory = dataPortServiceFactory;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);

        IQueryable<Appointment> query = _context.Appointments
            .Include(a => a.Doctor).ThenInclude(d => d.IdNavigation)
            .Include(a => a.Patient).ThenInclude(p => p.IdNavigation);

        if (User.IsInRole("patient"))
        {
            query = query.Where(a => a.Patientid == user.Id);
        }
        else if (User.IsInRole("doctor"))
        {
            query = query.Where(a => a.Doctorid == user.Id);
        }

        return View(await query.ToListAsync());
    }

    public IActionResult Create(int? doctorId)
    {
        ViewData["Doctorid"] = new SelectList(_context.Doctors.Include(d => d.IdNavigation), "Id", "IdNavigation.Name", doctorId);
        ViewData["Patientid"] = new SelectList(_context.Patients.Include(p => p.IdNavigation), "Id", "IdNavigation.Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Datetime,Durationminutes,Status,Patientid,Doctorid")] Appointment appointment)
    {
        var minDate = DateTime.Now.Date;
        var maxDate = DateTime.Now.AddYears(1);

        if (appointment.Datetime < minDate || appointment.Datetime > maxDate)
        {
            ModelState.AddModelError("Datetime", "The appointment date must be between today and one year from now.");
        }

        var isBusy = await _context.Appointments.AnyAsync(a => a.Doctorid == appointment.Doctorid && a.Datetime == appointment.Datetime);
        if (isBusy)
        {
            ModelState.AddModelError("Datetime", "The doctor already has an appointment scheduled for this exact time.");
        }

        if (ModelState.IsValid)
        {
            _context.Add(appointment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["Doctorid"] = new SelectList(_context.Doctors.Include(d => d.IdNavigation), "Id", "IdNavigation.Name", appointment.Doctorid);
        ViewData["Patientid"] = new SelectList(_context.Patients.Include(p => p.IdNavigation), "Id", "IdNavigation.Name", appointment.Patientid);
        return View(appointment);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment == null) return NotFound();

        ViewData["Doctorid"] = new SelectList(_context.Doctors.Include(d => d.IdNavigation), "Id", "IdNavigation.Name", appointment.Doctorid);
        ViewData["Patientid"] = new SelectList(_context.Patients.Include(p => p.IdNavigation), "Id", "IdNavigation.Name", appointment.Patientid);
        return View(appointment);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Datetime,Durationminutes,Status,Patientid,Doctorid")] Appointment appointment)
    {
        if (id != appointment.Id) return NotFound();

        var minDate = DateTime.Now.Date;
        var maxDate = DateTime.Now.AddYears(1);

        if (appointment.Datetime < minDate || appointment.Datetime > maxDate)
        {
            ModelState.AddModelError("Datetime", "The appointment date must be between today and one year from now.");
        }

        var isBusy = await _context.Appointments.AnyAsync(a => a.Id != id && a.Doctorid == appointment.Doctorid && a.Datetime == appointment.Datetime);
        if (isBusy)
        {
            ModelState.AddModelError("Datetime", "The doctor already has another appointment scheduled for this exact time.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(appointment);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AppointmentExists(appointment.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }

        ViewData["Doctorid"] = new SelectList(_context.Doctors.Include(d => d.IdNavigation), "Id", "IdNavigation.Name", appointment.Doctorid);
        ViewData["Patientid"] = new SelectList(_context.Patients.Include(p => p.IdNavigation), "Id", "IdNavigation.Name", appointment.Patientid);
        return View(appointment);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var appointment = await _context.Appointments
            .Include(a => a.Doctor).ThenInclude(d => d.IdNavigation)
            .Include(a => a.Patient).ThenInclude(p => p.IdNavigation)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (appointment == null) return NotFound();

        return View(appointment);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment != null) _context.Appointments.Remove(appointment);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AppointmentExists(int id)
    {
        return _context.Appointments.Any(e => e.Id == id);
    }

    [HttpGet]
    [Authorize(Roles = "admin")]
    public IActionResult Import()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Import(IFormFile fileExcel, CancellationToken cancellationToken)
    {
        if (fileExcel == null || fileExcel.Length == 0)
        {
            TempData["ErrorMessage"] = "Please select a valid Excel file.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            var importService = _dataPortServiceFactory.GetImportService(fileExcel.ContentType);
            using var stream = fileExcel.OpenReadStream();
            var errors = await importService.ImportFromStreamAsync(stream, cancellationToken);

            if (errors.Any())
            {
                TempData["WarningMessage"] = $"Import completed with {errors.Count} skipped rows.";
                TempData["ImportErrors"] = string.Join("||", errors);
            }
            else
            {
                TempData["SuccessMessage"] = "Data imported successfully without any errors.";
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Import failed: {ex.Message}";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export(CancellationToken cancellationToken)
    {
        try
        {
            var exportService = _dataPortServiceFactory.GetExportService("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            var memoryStream = new MemoryStream();
            await exportService.WriteToAsync(memoryStream, cancellationToken);
            memoryStream.Position = 0;
            return File(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Appointments.xlsx");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Export failed: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }
}