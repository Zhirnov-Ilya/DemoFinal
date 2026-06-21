using System;
using System.Collections.Generic;

namespace Shoes_demo_exam.Models;

public partial class PickUpPoint
{
    public int Id { get; set; }

    public string? Adress { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
