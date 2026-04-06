using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using WebMVC.Infrastructure.models;

namespace WebMVC.Controllers;

public class DoctorsController : Controller
{
    private readonly applicationdbcontext _context;

    public DoctorsController(applicationdbcontext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var doctors = await _context.Doctors
            .Include(d => d.IdNavigation)
            .Include(d => d.Specializations)
            .ToListAsync();

        return View(doctors);
    }

    public IActionResult Create()
    {
        ViewData["Specializations"] = new MultiSelectList(_context.Specializations, "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name, string email, string password, int[] selectedSpecializations)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ModelState.AddModelError(string.Empty, "Invalid input data.");
            ViewData["Specializations"] = new MultiSelectList(_context.Specializations, "Id", "Name");
            return View();
        }

        var user = new User
        {
            Name = name,
            Email = email,
            Password = password,
            Usertype = "Doctor"
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var doctor = new Doctor { Id = user.Id };

        if (selectedSpecializations != null && selectedSpecializations.Length > 0)
        {
            var specs = _context.Specializations.Where(s => selectedSpecializations.Contains(s.Id)).ToList();
            foreach (var s in specs)
            {
                doctor.Specializations.Add(s);
            }
        }

        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var doctor = await _context.Doctors
            .Include(d => d.IdNavigation)
            .Include(d => d.Specializations)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (doctor == null) return NotFound();

        var selectedSpecs = doctor.Specializations.Select(s => s.Id).ToList();
        ViewData["Specializations"] = new MultiSelectList(_context.Specializations, "Id", "Name", selectedSpecs);

        return View(doctor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, string name, string email, string password, int[] selectedSpecializations)
    {
        var doctor = await _context.Doctors
            .Include(d => d.IdNavigation)
            .Include(d => d.Specializations)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (doctor == null) return NotFound();

        doctor.IdNavigation.Name = name;
        doctor.IdNavigation.Email = email;
        doctor.IdNavigation.Password = password;

        doctor.Specializations.Clear();
        if (selectedSpecializations != null && selectedSpecializations.Length > 0)
        {
            var specs = _context.Specializations.Where(s => selectedSpecializations.Contains(s.Id)).ToList();
            foreach (var s in specs)
            {
                doctor.Specializations.Add(s);
            }
        }

        _context.Update(doctor);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var doctor = await _context.Doctors
            .Include(d => d.IdNavigation)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (doctor == null) return NotFound();

        return View(doctor);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var doctor = await _context.Doctors
            .Include(d => d.Specializations)
            .FirstOrDefaultAsync(d => d.Id == id);

        var user = await _context.Users.FindAsync(id);

        if (doctor != null)
        {
            doctor.Specializations.Clear();
            _context.Doctors.Remove(doctor);
        }

        if (user != null)
        {
            _context.Users.Remove(user);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}