using System;
using System.Collections.Generic;

namespace AvaloniaApplication6.Models;

public partial class User
{
    public int UserId { get; set; }

    public int MainId { get; set; }

    public int RoleId { get; set; }

    public DateTime? Login { get; set; }

    public bool? DateIn { get; set; }

    public virtual Main Main { get; set; } = null!;

    public virtual Role Role { get; set; } = null!;
}
