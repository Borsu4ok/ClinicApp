using System;
using System.Collections.Generic;

namespace WebMVC.Infrastructure.models;

public partial class Appointment
{
    public int Id { get; set; }

    public DateTime Datetime { get; set; }

    public int Durationminutes { get; set; }

    public string Status { get; set; } = null!;

    public int Patientid { get; set; }

    public int Doctorid { get; set; }

    public virtual Doctor Doctor { get; set; } = null!;

    public virtual Invoice? Invoice { get; set; }

    public virtual Medicalrecord? Medicalrecord { get; set; }

    public virtual Patient Patient { get; set; } = null!;

    public virtual ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
}
