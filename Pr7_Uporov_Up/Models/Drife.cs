using System;
using System.Collections.Generic;

namespace Pr7_Uporov_Up.Models;

public partial class Drife
{
    public short Id { get; set; }

    public short ScooterId { get; set; }

    public short UserId { get; set; }

    public DateOnly DateStart { get; set; }

    public TimeOnly TimeStart { get; set; }

    public DateOnly? DateFinish { get; set; }

    public TimeOnly? TimeFinish { get; set; }

    public int? Length { get; set; }

    public int? TimeCount { get; set; }

    public decimal? Price { get; set; }

    public short StatusDriveId { get; set; }

    public short? StatusPayId { get; set; }

    public virtual Scooter Scooter { get; set; } = null!;

    public virtual StatusesDrive StatusDrive { get; set; } = null!;

    public virtual StatusesPay? StatusPay { get; set; }

    public virtual User User { get; set; } = null!;
}
