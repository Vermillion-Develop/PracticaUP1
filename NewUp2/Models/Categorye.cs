using System;
using System.Collections.Generic;

namespace NewUp2.Models;

public partial class Categorye
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<SecondCategorye> SecondCategoryes { get; set; } = new List<SecondCategorye>();
}
