using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WebMVC.Infrastructure.models;

namespace WebMVC.Controllers;

[Authorize]
public class ManageController : Controller
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly applicationdbcontext _context;

    public ManageController(UserManager<User> userManager, SignInManager<User> signInManager, applicationdbcontext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _context.Users
            .Include(u => u.Patient)
            .FirstOrDefaultAsync(u => u.UserName == User.Identity.Name);

        if (user == null) return NotFound();

        return View(user);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile(string name, string phoneNumber)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        user.Name = name;
        user.PhoneNumber = phoneNumber;

        var result = await _userManager.UpdateAsync(user);

        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = "Profile updated successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = "Failed to update profile.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TopUpBalance(decimal amount)
    {
        if (amount <= 0)
        {
            TempData["ErrorMessage"] = "Amount must be greater than zero.";
            return RedirectToAction(nameof(Index));
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        var patient = await _context.Patients.FindAsync(user.Id);
        if (patient != null)
        {
            patient.Balance += amount;
            _context.Update(patient);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Successfully added ${amount} to your balance.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAccount()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        if (User.IsInRole("admin"))
        {
            TempData["ErrorMessage"] = "Administrator accounts cannot be self-deleted for safety reasons.";
            return RedirectToAction(nameof(Index));
        }

        var patient = await _context.Patients.FindAsync(user.Id);
        if (patient != null)
        {
            var hasAppointments = await _context.Appointments.AnyAsync(a => a.Patientid == user.Id);
            if (hasAppointments)
            {
                TempData["ErrorMessage"] = "Cannot delete account: you have active or past appointments. Please contact support.";
                return RedirectToAction(nameof(Index));
            }
            _context.Patients.Remove(patient);
        }

        await _context.SaveChangesAsync();

        await _signInManager.SignOutAsync();
        var result = await _userManager.DeleteAsync(user);

        if (result.Succeeded)
        {
            return RedirectToAction("Index", "Home");
        }

        TempData["ErrorMessage"] = "An error occurred while deleting your account.";
        return RedirectToAction(nameof(Index));
    }
}