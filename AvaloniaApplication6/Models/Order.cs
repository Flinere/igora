using System;
using System.Collections.Generic;


namespace AvaloniaApplication6.Models;

public partial class Order
{
    
    public int OrderId { get; set; }

    public int NumberOrder { get; set; }

    public DateTime? DataCreate { get; set; }

    public int? ClientId { get; set; }
    

    public int? StatusId { get; set; }

    public DateOnly? DateClose { get; set; }

    public string? TimeRent { get; set; }

    public virtual Client? Client { get; set; }

    public virtual Status? Status { get; set; }
    public virtual ICollection<Service1> Service1s { get; set; } = new List<Service1>();
}
