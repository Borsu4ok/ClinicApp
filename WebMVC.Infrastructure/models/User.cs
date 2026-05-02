using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebMVC.Infrastructure.models;

public partial class User : IdentityUser<int>
{
    public string Name { get; set; } = null!;

    [Column("UserType")]
    public string Usertype { get; set; } = null!;

    public virtual Administrator? Administrator { get; set; }
    public virtual Doctor? Doctor { get; set; }
    public virtual Patient? Patient { get; set; }
}