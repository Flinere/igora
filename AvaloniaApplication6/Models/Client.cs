using System;
using System.Collections.Generic;

namespace AvaloniaApplication6.Models;

public partial class Client
{
    public int ClientId { get; set; }

    public DateOnly? Birthday { get; set; }

    public int PasSerial { get; set; }

    public int PasNum { get; set; }

    public int MainId { get; set; }

    public int AddresId { get; set; }

    public virtual Addre Addres { get; set; } = null!;

    public virtual Main Main { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
