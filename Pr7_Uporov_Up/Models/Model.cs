using System;
using System.Collections.Generic;

namespace Pr7_Uporov_Up.Models;

public partial class Model
{
    public short Id { get; set; }

    public string ModelName { get; set; } = null!;

    public int Speed { get; set; }

    public int Length { get; set; }

    public int Power { get; set; }

    public int Weight { get; set; }

    public decimal PriceMinets { get; set; }

    public virtual ICollection<Scooter> Scooters { get; set; } = new List<Scooter>();
}
