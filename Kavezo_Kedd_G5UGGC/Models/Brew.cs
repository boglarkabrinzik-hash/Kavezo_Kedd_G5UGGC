using System;
using System.Collections.Generic;

namespace Kavezo_Kedd_G5UGGC.Models;

public partial class Brew
{
    public int Id { get; set; }

    public int CoffeeId { get; set; }

    public string Method { get; set; } = null!;

    public decimal DoseG { get; set; }

    public decimal WaterG { get; set; }

    public int BrewTimeSec { get; set; }

    public decimal? Tds { get; set; }

    public byte Rating { get; set; }

    public DateTime BrewedAt { get; set; }

    public virtual Coffee Coffee { get; set; } = null!;
}
