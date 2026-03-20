using System;
using System.Collections.Generic;

namespace Pr7_Uporov_Up.Models;

public partial class StatusesDrive
{
    public short Id { get; set; }

    public string StatusName { get; set; } = null!;

    public virtual ICollection<Drife> Drives { get; set; } = new List<Drife>();
}
