using System;
using System.Collections.Generic;

namespace Shoes_demo_exam.Models;

public partial class Status
{
    public int Id { get; set; }

    public string? StatusName { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
