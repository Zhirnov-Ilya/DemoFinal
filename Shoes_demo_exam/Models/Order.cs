using System;
using System.Collections.Generic;

namespace Shoes_demo_exam.Models;

public partial class Order
{
    public int Id { get; set; }

    public DateOnly? DateCreation { get; set; }

    public DateOnly? DateDelivery { get; set; }

    public int? PickUpPointId { get; set; }

    public int? UserId { get; set; }

    public int? SpecialCode { get; set; }

    public int? StatusId { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual PickUpPoint? PickUpPoint { get; set; }

    public virtual Status? Status { get; set; }

    public virtual User? User { get; set; }
}
