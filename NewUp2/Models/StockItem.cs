using System;
using System.Collections.Generic;

namespace NewUp2.Models;

public partial class StockItem
{
    public int Id { get; set; }

    public int? ProductId { get; set; }

    public decimal? Size { get; set; }

    public int? CountForOrder { get; set; }

    public virtual Product? Product { get; set; }

    public virtual Size? SizeNavigation { get; set; }
}
