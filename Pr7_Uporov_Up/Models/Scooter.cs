using System;
using System.Collections.Generic;

namespace Pr7_Uporov_Up.Models;

public partial class Scooter
{
    public short Id { get; set; }

    public string SerialNum { get; set; } = null!;

    public short ModelId { get; set; }

    public DateOnly DateBuy { get; set; }

    public int Mileage { get; set; }

    public int Charge { get; set; }

    public string Location { get; set; } = null!;

    public short StatusScooter { get; set; }

    public virtual ICollection<Drife> Drives { get; set; } = new List<Drife>();

    public virtual Model Model { get; set; } = null!;

    public virtual StatusesScooter StatusesScooter { get; set; } = null!;
}
