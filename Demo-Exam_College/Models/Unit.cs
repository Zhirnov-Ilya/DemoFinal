using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ShoesShop.Models;

[Table("unit")]
public partial class Unit
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name_unit")]
    [StringLength(50)]
    public string? NameUnit { get; set; }

    [InverseProperty("Unit")]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
