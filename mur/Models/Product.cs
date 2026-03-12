using System;
using System.Collections.Generic;

namespace mur.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Article { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Category { get; set; } = null!;

    public string? Description { get; set; }

    public string Manufacturer { get; set; } = null!;

    public string Supplier { get; set; } = null!;

    public decimal Price { get; set; }

    public string Unit { get; set; } = null!;

    public int Quantity { get; set; }

    public int Discount { get; set; }

    public string? PhotoPath { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
