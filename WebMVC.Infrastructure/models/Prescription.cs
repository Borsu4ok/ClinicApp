using System;
using System.Collections.Generic;

namespace WebMVC.Infrastructure.models;

public partial class Prescription
{
    public int Id { get; set; }

    public int Appointmentid { get; set; }

    public int Medicationid { get; set; }

    public string Dosage { get; set; } = null!;

    public virtual Appointment Appointment { get; set; } = null!;

    public virtual Medication Medication { get; set; } = null!;
}
