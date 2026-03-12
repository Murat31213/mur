using System;
using System.Collections.Generic;

namespace mur.Models;

public partial class Order
{
    public int Id { get; set; }

    public string OrderNumber { get; set; } = null!;

    public DateOnly OrderDate { get; set; }

    public DateOnly? DeliveryDate { get; set; }

    public string PickupAddress { get; set; } = null!;

    public int? UserId { get; set; }

    public string PickupCode { get; set; } = null!;

    public string Status { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual User? User { get; set; }
}
