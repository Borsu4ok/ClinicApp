using ClosedXML.Excel;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WebMVC.Infrastructure.models;

namespace WebMVC.Infrastructure.Services;

public class AppointmentImportService : IImportService<Appointment>
{
    private readonly applicationdbcontext _context;
    private readonly UserManager<User> _userManager;

    public AppointmentImportService(applicationdbcontext context, UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<List<string>> ImportFromStreamAsync(Stream stream, CancellationToken cancellationToken)
    {
        if (!stream.CanRead) throw new ArgumentException("Stream cannot be read", nameof(stream));

        List<string> errors = new List<string>();

        using (XLWorkbook workBook = new XLWorkbook(stream))
        {
            foreach (IXLWorksheet worksheet in workBook.Worksheets)
            {
                var doctorName = worksheet.Name;
                if (string.IsNullOrWhiteSpace(doctorName)) continue;

                var doctor = await EnsureDoctorExistsAsync(doctorName, cancellationToken);
                int rowIndex = 2;

                foreach (var row in worksheet.RowsUsed().Skip(1))
                {
                    await ProcessRowAsync(row, doctor, rowIndex, worksheet.Name, errors, cancellationToken);
                    rowIndex++;
                }
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return errors;
    }

    private async Task<Doctor> EnsureDoctorExistsAsync(string name, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Name == name && u.Usertype == "Doctor", cancellationToken);
        if (user == null)
        {
            var email = $"{name.Replace(" ", "").ToLower()}@clinic.com";

            if (await _userManager.FindByEmailAsync(email) != null)
            {
                email = $"{name.Replace(" ", "").ToLower()}{new Random().Next(100, 999)}@clinic.com";
            }

            user = new User
            {
                Name = name,
                UserName = email,
                Email = email,
                Usertype = "Doctor"
            };

            var result = await _userManager.CreateAsync(user, "Imported_123!");
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"Failed to create Doctor '{name}': {errors}");
            }

            await _userManager.AddToRoleAsync(user, "doctor");
            var newDoctor = new Doctor { Id = user.Id };
            _context.Doctors.Add(newDoctor);
            await _context.SaveChangesAsync(cancellationToken);
            return newDoctor;
        }

        var existingDoctor = await _context.Doctors.FirstOrDefaultAsync(d => d.Id == user.Id, cancellationToken);
        if (existingDoctor == null)
        {
            existingDoctor = new Doctor { Id = user.Id };
            _context.Doctors.Add(existingDoctor);
            await _context.SaveChangesAsync(cancellationToken);
        }
        return existingDoctor;
    }

    private async Task ProcessRowAsync(IXLRow row, Doctor doctor, int rowIndex, string sheetName, List<string> errors, CancellationToken cancellationToken)
    {
        var dateTimeStr = row.Cell(1).Value.ToString();
        var durationStr = row.Cell(2).Value.ToString();
        var statusStr = row.Cell(3).Value.ToString();
        var patientName = row.Cell(4).Value.ToString();

        if (string.IsNullOrWhiteSpace(dateTimeStr) || string.IsNullOrWhiteSpace(patientName))
        {
            errors.Add($"Sheet '{sheetName}', Row {rowIndex}: Missing Date/Time or Patient Name.");
            return;
        }

        if (!DateTime.TryParse(dateTimeStr, out DateTime dateTime))
        {
            errors.Add($"Sheet '{sheetName}', Row {rowIndex}: Invalid Date/Time format '{dateTimeStr}'.");
            return;
        }

        dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Unspecified);

        if (!int.TryParse(durationStr, out int duration)) duration = 30;
        if (string.IsNullOrWhiteSpace(statusStr)) statusStr = "Scheduled";

        var minDate = DateTime.Now.Date;
        var maxDate = DateTime.Now.AddYears(1);

        if (dateTime < minDate || dateTime > maxDate)
        {
            errors.Add($"Sheet '{sheetName}', Row {rowIndex}: Date {dateTime:g} is out of allowed range.");
            return;
        }

        var isBusy = await _context.Appointments.AnyAsync(a => a.Doctorid == doctor.Id && a.Datetime == dateTime, cancellationToken);
        if (isBusy)
        {
            errors.Add($"Sheet '{sheetName}', Row {rowIndex}: Doctor already has an appointment at {dateTime:g}.");
            return;
        }

        var isPendingBusy = _context.Appointments.Local.Any(a => a.Doctorid == doctor.Id && a.Datetime == dateTime);
        if (isPendingBusy)
        {
            errors.Add($"Sheet '{sheetName}', Row {rowIndex}: Duplicate appointment in the import file at {dateTime:g}.");
            return;
        }

        var patient = await EnsurePatientExistsAsync(patientName, cancellationToken);

        var appointment = new Appointment
        {
            Datetime = dateTime,
            Durationminutes = duration,
            Status = statusStr,
            Patientid = patient.Id,
            Doctorid = doctor.Id
        };

        _context.Appointments.Add(appointment);
    }

    private async Task<Patient> EnsurePatientExistsAsync(string name, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Name == name && u.Usertype == "Patient", cancellationToken);
        if (user == null)
        {
            var email = $"{name.Replace(" ", "").ToLower()}@patient.com";

            if (await _userManager.FindByEmailAsync(email) != null)
            {
                email = $"{name.Replace(" ", "").ToLower()}{new Random().Next(100, 999)}@patient.com";
            }

            user = new User
            {
                Name = name,
                UserName = email,
                Email = email,
                Usertype = "Patient"
            };

            var result = await _userManager.CreateAsync(user, "Imported_123!");
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"Failed to create Patient '{name}': {errors}");
            }

            await _userManager.AddToRoleAsync(user, "patient");
            var newPatient = new Patient
            {
                Id = user.Id,
                Balance = 0,
                MedicalHistory = "",
                Phone = "",
                Address = "",
                Gender = ""
            };
            _context.Patients.Add(newPatient);
            await _context.SaveChangesAsync(cancellationToken);
            return newPatient;
        }

        var existingPatient = await _context.Patients.FirstOrDefaultAsync(p => p.Id == user.Id, cancellationToken);
        if (existingPatient == null)
        {
            existingPatient = new Patient { Id = user.Id, Balance = 0, MedicalHistory = "", Phone = "", Address = "", Gender = "" };
            _context.Patients.Add(existingPatient);
            await _context.SaveChangesAsync(cancellationToken);
        }
        return existingPatient;
    }
}