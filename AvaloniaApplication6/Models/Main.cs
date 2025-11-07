using System;
using System.Collections.Generic;
using Avalonia.Media.Imaging;

namespace AvaloniaApplication6.Models;

public partial class Main
{
    public int MainId { get; set; }

    public string Name { get; set; } = null!;

    public string Password { get; set; } = null!;

    public int MailId { get; set; }
    
    public string? image { get; set; } 

    public virtual ICollection<Client> Clients { get; set; } = new List<Client>();

    public virtual Mail Mail { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();

   
}
