using System;
using System.Collections.Generic;

namespace NewUp2.Models;

public partial class SecondCategorye
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int? CategoryId { get; set; }

    public virtual Categorye? Category { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
