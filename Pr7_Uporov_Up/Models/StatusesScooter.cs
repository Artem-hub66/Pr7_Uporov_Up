using System;
using System.Collections.Generic;

namespace Pr7_Uporov_Up.Models;

public partial class StatusesScooter
{
    public short Id { get; set; }

    public string StatusName { get; set; } = null!;

    public virtual ICollection<Scooter> Scooters { get; set; } = new List<Scooter>();
}
