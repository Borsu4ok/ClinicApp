using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebMVC.Infrastructure.models;
using System.Linq;
using System.Threading.Tasks;

namespace WebMVC.Controllers;

[Authorize]
public class DoctorsController : Controller
{
    private readonly applicationdbcontext _context;
    private readonly UserManager<User> _userManager;

    public DoctorsController(applicationdbcontext context, UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var doctors = await _context.Doctors
            .Include(d => d.IdNavigation)
            .Include(d => d.Specializations)
            .ToListAsync();
        return View(doctors);
    }

    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Specializations = await _context.Specializations.ToListAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Create(string name, string email, string password, int[] selectedSpecializations)
    {
        var user = new User { Name = name, Email = email, UserName = email, Usertype = "Doctor" };
        var result = await _userManager.CreateAsync(user, password);

        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, "doctor");

            var doctor = new Doctor { Id = user.Id };
            if (selectedSpecializations != null && selectedSpecializations.Length > 0)
            {
                foreach (var specId in selectedSpecializations)
                {
                    var spec = await _context.Specializations.FindAsync(specId);
                    if (spec != null) doctor.Specializations.Add(spec);
                }
            }

            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        ViewBag.Specializations = await _context.Specializations.ToListAsync();
        return View();
    }

    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var doctor = await _context.Doctors
            .Include(d => d.IdNavigation)
            .Include(d => d.Specializations)
            .FirstOrDefaultAsync(d => d.Id == id);
        if (doctor == null) return NotFound();

        ViewBag.AllSpecializations = await _context.Specializations.ToListAsync();
        return View(doctor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Edit(int id, string name, string email, int[] selectedSpecializations)
    {
        var doctor = await _context.Doctors
            .Include(d => d.IdNavigation)
            .Include(d => d.Specializations)
            .FirstOrDefaultAsync(d => d.Id == id);
        if (doctor == null) return NotFound();

        doctor.IdNavigation.Name = name;
        doctor.IdNavigation.Email = email;
        doctor.IdNavigation.UserName = email;

        doctor.Specializations.Clear();
        if (selectedSpecializations != null && selectedSpecializations.Length > 0)
        {
            foreach (var specId in selectedSpecializations)
            {
                var spec = await _context.Specializations.FindAsync(specId);
                if (spec != null) doctor.Specializations.Add(spec);
            }
        }

        _context.Update(doctor);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var doctor = await _context.Doctors.Include(d => d.IdNavigation).FirstOrDefaultAsync(d => d.Id == id);
        if (doctor == null) return NotFound();
        return View(doctor);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var hasAppointments = await _context.Appointments.AnyAsync(a => a.Doctorid == id);
        if (hasAppointments)
        {
            TempData["ErrorMessage"] = "Cannot delete Doctor: they have existing appointments.";
            return RedirectToAction(nameof(Index));
        }

        var doctor = await _context.Doctors.Include(d => d.Specializations).FirstOrDefaultAsync(d => d.Id == id);
        var user = await _userManager.FindByIdAsync(id.ToString());

        if (doctor != null)
        {
            doctor.Specializations.Clear();
            _context.Doctors.Remove(doctor);
        }

        await _context.SaveChangesAsync();

        if (user != null)
        {
            await _userManager.DeleteAsync(user);
        }

        return RedirectToAction(nameof(Index));
    }
}