using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WebMVC.Infrastructure.models;

namespace WebMVC.Infrastructure.Services;

public class AppointmentExportService : IExportService<Appointment>
{
    private readonly applicationdbcontext _context;
    private static readonly IReadOnlyList<string> HeaderNames = new string[]
    {
        "Date and Time",
        "Duration (min)",
        "Status",
        "Patient Name",
        "Patient Phone"
    };

    public AppointmentExportService(applicationdbcontext context)
    {
        _context = context;
    }

    public async Task WriteToAsync(Stream stream, CancellationToken cancellationToken)
    {
        if (!stream.CanWrite) throw new ArgumentException("Stream is not writable");

        var appointments = await _context.Appointments
            .Include(a => a.Doctor).ThenInclude(d => d.IdNavigation)
            .Include(a => a.Patient).ThenInclude(p => p.IdNavigation)
            .ToListAsync(cancellationToken);

        var doctorGroups = appointments.GroupBy(a => a.Doctor.IdNavigation.Name);

        using (var workbook = new XLWorkbook())
        {
            foreach (var group in doctorGroups)
            {
                var sheetName = group.Key.Length > 31 ? group.Key.Substring(0, 31) : group.Key;
                var worksheet = workbook.Worksheets.Add(sheetName);
                WriteHeaders(worksheet);
                WriteAppointments(worksheet, group.ToList());
            }
            workbook.SaveAs(stream);
        }
    }

    private void WriteHeaders(IXLWorksheet worksheet)
    {
        for (int i = 0; i < HeaderNames.Count; i++)
        {
            worksheet.Cell(1, i + 1).Value = HeaderNames[i];
        }
        worksheet.Row(1).Style.Font.Bold = true;
    }

    private void WriteAppointments(IXLWorksheet worksheet, List<Appointment> appointments)
    {
        int rowIndex = 2;
        foreach (var app in appointments)
        {
            worksheet.Cell(rowIndex, 1).Value = app.Datetime.ToString("yyyy-MM-dd HH:mm");
            worksheet.Cell(rowIndex, 2).Value = app.Durationminutes;
            worksheet.Cell(rowIndex, 3).Value = app.Status;
            worksheet.Cell(rowIndex, 4).Value = app.Patient.IdNavigation.Name;
            worksheet.Cell(rowIndex, 5).Value = app.Patient.Phone ?? "N/A";
            rowIndex++;
        }
    }
}