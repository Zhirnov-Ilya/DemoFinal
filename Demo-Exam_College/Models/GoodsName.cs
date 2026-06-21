using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ShoesShop.Models;

[Table("goods_name")]
public partial class GoodsName
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name_product")]
    [StringLength(255)]
    public string? NameProduct { get; set; }

    [InverseProperty("NameProduct")]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
