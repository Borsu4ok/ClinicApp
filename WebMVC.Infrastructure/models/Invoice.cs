using System;
using System.Collections.Generic;

namespace WebMVC.Infrastructure.models;

public partial class Invoice
{
    public int Id { get; set; }

    public decimal Amount { get; set; }

    public string Paymentstatus { get; set; } = null!;

    public int Appointmentid { get; set; }

    public virtual Appointment Appointment { get; set; } = null!;

    public virtual Payment? Payment { get; set; }
}
