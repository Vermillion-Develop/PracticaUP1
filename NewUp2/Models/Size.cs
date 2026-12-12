using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace NewUp2.Models;

public partial class Size
{
    public decimal SizeName { get; set; }

    public virtual ICollection<ProductsInOrder> ProductsInOrders { get; set; } = new List<ProductsInOrder>();

    public virtual ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();

    [NotMapped]
    public bool IsAvailable { get; set; }
}
