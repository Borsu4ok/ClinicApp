using System;
using System.Collections.Generic;

namespace WebMVC.Infrastructure.models;

public partial class Patient
{
    public int Id { get; set; }

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public string? Gender { get; set; }

    public DateOnly? Dateofbirth { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual User IdNavigation { get; set; } = null!;
}
