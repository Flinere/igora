using System;
using System.Collections.Generic;

namespace AvaloniaApplication6.Models;

public partial class Mail
{
    public int MailId { get; set; }

    public string Mail1 { get; set; } = null!;

    public virtual ICollection<Main> Mains { get; set; } = new List<Main>();
}
