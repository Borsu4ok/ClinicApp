using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebMVC.Infrastructure.models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace WebMVC.Controllers;

[Authorize(Roles = "admin,doctor")]
public class PatientsController : Controller
{
    private readonly applicationdbcontext _context;
    private readonly UserManager<User> _userManager;

    public PatientsController(applicationdbcontext context, UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var patients = await _context.Patients.Include(p => p.IdNavigation).ToListAsync();
        return View(patients);
    }

    [Authorize(Roles = "admin")]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Create(string name, string email, string password, string phone, string address, string gender, DateOnly dateofbirth)
    {
        var minDate = DateOnly.FromDateTime(DateTime.Now.AddYears(-120));
        var maxDate = DateOnly.FromDateTime(DateTime.Now);

        if (dateofbirth < minDate || dateofbirth > maxDate)
        {
            ViewBag.ErrorMessage = "Invalid Date of Birth.";
            return View();
        }

        var user = new User { Name = name, Email = email, UserName = email, Usertype = "Patient" };
        var result = await _userManager.CreateAsync(user, password);

        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, "patient");

            var patient = new Patient
            {
                Id = user.Id,
                Phone = phone,
                Address = address,
                Gender = gender,
                Dateofbirth = dateofbirth,
                Balance = 0,
                MedicalHistory = ""
            };

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View();
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var patient = await _context.Patients.Include(p => p.IdNavigation).FirstOrDefaultAsync(p => p.Id == id);
        if (patient == null) return NotFound();
        return View(patient);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, string name, string email, string phone, string address, string gender, DateOnly dateofbirth, decimal balance, string medicalHistory)
    {
        var minDate = DateOnly.FromDateTime(DateTime.Now.AddYears(-120));
        var maxDate = DateOnly.FromDateTime(DateTime.Now);

        if (dateofbirth < minDate || dateofbirth > maxDate)
        {
            TempData["ErrorMessage"] = "Invalid Date of Birth.";
            return RedirectToAction(nameof(Edit), new { id = id });
        }

        var patient = await _context.Patients.Include(p => p.IdNavigation).FirstOrDefaultAsync(p => p.Id == id);
        if (patient == null) return NotFound();

        patient.IdNavigation.Name = name;
        patient.IdNavigation.Email = email;
        patient.IdNavigation.UserName = email;
        patient.Phone = phone;
        patient.Address = address;
        patient.Gender = gender;
        patient.Dateofbirth = dateofbirth;
        patient.Balance = balance;
        patient.MedicalHistory = medicalHistory;

        _context.Update(patient);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var patient = await _context.Patients.Include(p => p.IdNavigation).FirstOrDefaultAsync(p => p.Id == id);
        if (patient == null) return NotFound();
        return View(patient);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var hasAppointments = await _context.Appointments.AnyAsync(a => a.Patientid == id);
        if (hasAppointments)
        {
            TempData["ErrorMessage"] = "Cannot delete Patient: they have existing appointments.";
            return RedirectToAction(nameof(Index));
        }

        var patient = await _context.Patients.FindAsync(id);
        var user = await _userManager.FindByIdAsync(id.ToString());

        if (patient != null) _context.Patients.Remove(patient);
        await _context.SaveChangesAsync();

        if (user != null) await _userManager.DeleteAsync(user);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TopUp(int id, decimal amount)
    {
        var patient = await _context.Patients.FindAsync(id);
        if (patient != null)
        {
            patient.Balance += amount;
            _context.Update(patient);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}