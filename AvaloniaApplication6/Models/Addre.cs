using System;
using System.Collections.Generic;

namespace AvaloniaApplication6.Models;

public partial class Addre
{
    public int AddresId { get; set; }

    public int Index { get; set; }

    public string Addres { get; set; } = null!;

    public virtual ICollection<Client> Clients { get; set; } = new List<Client>();
}
