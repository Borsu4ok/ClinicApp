using System;
using System.Collections.Generic;

namespace WebMVC.Infrastructure.models;

public partial class Doctor
{
    public int Id { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual User IdNavigation { get; set; } = null!;

    public virtual ICollection<Specialization> Specializations { get; set; } = new List<Specialization>();
}
