using System;
using System.Collections.Generic;

namespace Kavezo_Kedd_G5UGGC.Models;

public partial class Roaster
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string City { get; set; } = null!;

    public string? Website { get; set; }

    public virtual ICollection<Coffee> Coffees { get; set; } = new List<Coffee>();
}
