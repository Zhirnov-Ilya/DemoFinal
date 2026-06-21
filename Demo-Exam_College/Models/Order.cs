using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ShoesShop.Models;

[Table("orders")]
public partial class Order
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("date_creation")]
    public DateOnly? DateCreation { get; set; }

    [Column("date_delivery")]
    public DateOnly? DateDelivery { get; set; }

    [Column("pick_up_point_id")]
    public int? PickUpPointId { get; set; }

    [Column("user_id")]
    public int? UserId { get; set; }

    [Column("special_code")]
    public int? SpecialCode { get; set; }

    [Column("status_id")]
    public int? StatusId { get; set; }

    [InverseProperty("Order")]
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    [ForeignKey("PickUpPointId")]
    [InverseProperty("Orders")]
    public virtual PickUpPoint? PickUpPoint { get; set; }

    [ForeignKey("StatusId")]
    [InverseProperty("Orders")]
    public virtual Status? Status { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("Orders")]
    public virtual User? User { get; set; }
}
