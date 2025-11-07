using System;
using System.Collections.Generic;

namespace AvaloniaApplication6.Models;

public partial class Service1
{
    public int OrderId { get; set; }
    public virtual Order Order { get; set; } = null!;
    public int ServiceId { get; set; }

    public virtual Service Service { get; set; } = null!;
}
