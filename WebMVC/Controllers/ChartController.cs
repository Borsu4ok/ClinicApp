using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebMVC.Models.DTOs;
using WebMVC.Infrastructure.models;

namespace WebMVC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChartController : ControllerBase
    {
        private readonly applicationdbcontext _context;

        public ChartController(applicationdbcontext context)
        {
            _context = context;
        }

        [HttpGet("doctor-workload")]
        public async Task<IActionResult> GetDoctorWorkload([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            var query = _context.Appointments.AsQueryable();

            if (startDate.HasValue)
            {
                query = query.Where(a => a.Datetime >= startDate.Value.Date);
            }
            if (endDate.HasValue)
            {
                var nextDay = endDate.Value.Date.AddDays(1);
                query = query.Where(a => a.Datetime < nextDay);
            }

            var data = await query
                .GroupBy(a => a.Doctor.IdNavigation.Name)
                .Select(g => new DoctorWorkloadDto(g.Key, g.Count()))
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("appointments-by-date")]
        public async Task<IActionResult> GetAppointmentsByDate([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            var query = _context.Appointments.AsQueryable();

            if (startDate.HasValue)
            {
                query = query.Where(a => a.Datetime >= startDate.Value.Date);
            }
            if (endDate.HasValue)
            {
                var nextDay = endDate.Value.Date.AddDays(1);
                query = query.Where(a => a.Datetime < nextDay);
            }

            var dbData = await query
                .GroupBy(a => a.Datetime.Date)
                .Select(g => new { Date = g.Key, AppointmentsCount = g.Count() })
                .OrderBy(d => d.Date)
                .ToListAsync();

            var data = dbData
                .Select(d => new AppointmentsByDateDto(d.Date.ToString("yyyy-MM-dd"), d.AppointmentsCount))
                .ToList();

            return Ok(data);
        }
    }
}