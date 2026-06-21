using System;
using System.Collections.Generic;

namespace Shoes_demo_exam.Models;

public partial class User
{
    public int Id { get; set; }

    public string? Fio { get; set; }

    public int? RoleId { get; set; }

    public string? Login { get; set; }

    public string? PasswordUser { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Role? Role { get; set; }
}
