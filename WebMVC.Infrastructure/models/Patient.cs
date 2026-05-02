using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebMVC.Infrastructure.models;

public partial class Patient
{
    public int Id { get; set; }

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public string? Gender { get; set; }

    public DateOnly? Dateofbirth { get; set; }

    [Column("balance")]
    public decimal Balance { get; set; }

    [Column("medicalhistory")]
    public string? MedicalHistory { get; set; }

    public virtual User IdNavigation { get; set; } = null!;

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}