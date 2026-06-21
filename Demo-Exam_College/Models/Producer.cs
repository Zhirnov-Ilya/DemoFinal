using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ShoesShop.Models;

[Table("producer")]
public partial class Producer
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name_producer")]
    [StringLength(255)]
    public string? NameProducer { get; set; }

    [InverseProperty("Producer")]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
