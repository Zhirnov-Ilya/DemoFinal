using System;
using System.Collections.Generic;

namespace Shoes_demo_exam.Models;

public partial class Supplier
{
    public int Id { get; set; }

    public string? NameSupplier { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
