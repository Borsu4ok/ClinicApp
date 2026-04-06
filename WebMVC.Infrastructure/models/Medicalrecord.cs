using System;
using System.Collections.Generic;

namespace WebMVC.Infrastructure.models;

public partial class Medicalrecord
{
    public int Id { get; set; }

    public string? Diagnosis { get; set; }

    public string? Notes { get; set; }

    public int Appointmentid { get; set; }

    public virtual Appointment Appointment { get; set; } = null!;
}
