using System;
using System.Collections.Generic;

namespace Pr7_Uporov_Up.Models;

public partial class User
{
    public short Id { get; set; }

    public string UserName { get; set; } = null!;

    public short IdRole { get; set; }

    public string Telefone { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Pass { get; set; } = null!;

    public DateOnly DateRegist { get; set; }

    public virtual ICollection<Drife> Drives { get; set; } = new List<Drife>();

    public virtual Role Role { get; set; } = null!;
}
