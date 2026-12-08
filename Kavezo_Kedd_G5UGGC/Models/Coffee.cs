using System;
using System.Collections.Generic;

namespace Kavezo_Kedd_G5UGGC.Models;

public partial class Coffee
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int OriginId { get; set; }

    public int RoasterId { get; set; }

    public string Process { get; set; } = null!;

    public string RoastLevel { get; set; } = null!;

    public DateOnly RoastDate { get; set; }

    public int PriceHuf250g { get; set; }

    public decimal ScaScore { get; set; }

    public string? TastingNotes { get; set; }

    public virtual ICollection<Brew> Brews { get; set; } = new List<Brew>();

    public virtual Origin Origin { get; set; } = null!;

    public virtual Roaster Roaster { get; set; } = null!;
}
