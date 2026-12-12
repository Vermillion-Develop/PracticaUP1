using System;
using System.Collections.Generic;

namespace NewUp2.Models;

public partial class Product
{
    public int Id { get; set; }

    public int? SecondCategoryId { get; set; }

    public string? Image { get; set; }

    public string Name { get; set; } = null!;

    public int? ProductionId { get; set; }

    public string? Description { get; set; }

    public string? Sostav { get; set; }

    public decimal Price { get; set; }

    public virtual Production? Production { get; set; }

    public virtual ICollection<ProductsInOrder> ProductsInOrders { get; set; } = new List<ProductsInOrder>();

    public virtual SecondCategorye? SecondCategory { get; set; }

    public virtual ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();

    public int? TotalCount
    {
        get
        {
            return StockItems.Sum(x => x.CountForOrder);
        }
    }
    public string? MnogoMalo
    {
        get
        {
            int? kolvo = StockItems.Sum(x => x.CountForOrder);
            if(kolvo <= 5)
            {
                return " (Мало)";
            }
            else
            {
                return " (Много)";
            }
           
        }
    }
}
