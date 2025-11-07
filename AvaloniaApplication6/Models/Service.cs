using System;
using System.Collections.Generic;

namespace AvaloniaApplication6.Models;

public partial class Service
{
    public int ServiceId { get; set; }

    public string Name { get; set; } = null!;

    public string Kod { get; set; } = null!;

    public int Price { get; set; }

    public virtual ICollection<Service1> Service1s { get; set; } = new List<Service1>();
}
