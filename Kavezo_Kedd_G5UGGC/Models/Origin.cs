using System;
using System.Collections.Generic;

namespace Kavezo_Kedd_G5UGGC.Models;

public partial class Origin
{
    public int Id { get; set; }

    public string Country { get; set; } = null!;

    public string Region { get; set; } = null!;

    public int AltitudeM { get; set; }

    public decimal Latitude { get; set; }

    public decimal Longitude { get; set; }

    public virtual ICollection<Coffee> Coffees { get; set; } = new List<Coffee>();
}
