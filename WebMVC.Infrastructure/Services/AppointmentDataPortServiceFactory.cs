using System;
using Microsoft.AspNetCore.Identity;
using WebMVC.Infrastructure.models;

namespace WebMVC.Infrastructure.Services;

public class AppointmentDataPortServiceFactory : IDataPortServiceFactory<Appointment>
{
    private readonly applicationdbcontext _context;
    private readonly UserManager<User> _userManager;

    public AppointmentDataPortServiceFactory(applicationdbcontext context, UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public IImportService<Appointment> GetImportService(string contentType)
    {
        if (contentType.Contains("spreadsheetml") || contentType.Contains("excel") || contentType.Contains("octet-stream") || contentType.Contains("empty") || contentType.Contains("multipart"))
        {
            return new AppointmentImportService(_context, _userManager);
        }
        throw new InvalidOperationException($"File format '{contentType}' is not supported. Please upload an .xlsx file.");
    }

    public IExportService<Appointment> GetExportService(string contentType)
    {
        if (contentType.Contains("spreadsheetml") || contentType.Contains("excel"))
        {
            return new AppointmentExportService(_context);
        }
        throw new InvalidOperationException($"File format '{contentType}' is not supported for export.");
    }
}