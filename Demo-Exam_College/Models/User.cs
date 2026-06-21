using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ShoesShop.Models;

[Table("users")]
public partial class User
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("fio")]
    [StringLength(255)]
    public string? Fio { get; set; }

    [Column("role_id")]
    public int? RoleId { get; set; }

    [Column("login")]
    [StringLength(255)]
    public string? Login { get; set; }

    [Column("password_user")]
    [StringLength(255)]
    public string? PasswordUser { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    [ForeignKey("RoleId")]
    [InverseProperty("Users")]
    public virtual Role? Role { get; set; }
}
