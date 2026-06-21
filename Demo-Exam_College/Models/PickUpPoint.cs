using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ShoesShop.Models;

[Table("pick_up_point")]
public partial class PickUpPoint
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("adress")]
    [StringLength(255)]
    public string? Adress { get; set; }

    [InverseProperty("PickUpPoint")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
