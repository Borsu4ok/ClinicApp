using System;
using System.Collections.Generic;

namespace WebMVC.Infrastructure.models;

public partial class Payment
{
    public int Id { get; set; }

    public DateTime Paymentdate { get; set; }

    public decimal Amount { get; set; }

    public string Status { get; set; } = null!;

    public int Invoiceid { get; set; }

    public virtual Invoice Invoice { get; set; } = null!;
}
