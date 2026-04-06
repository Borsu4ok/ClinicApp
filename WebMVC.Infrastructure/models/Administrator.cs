using System;
using System.Collections.Generic;

namespace WebMVC.Infrastructure.models;

public partial class Administrator
{
    public int Id { get; set; }

    public string? Department { get; set; }

    public virtual User IdNavigation { get; set; } = null!;
}
