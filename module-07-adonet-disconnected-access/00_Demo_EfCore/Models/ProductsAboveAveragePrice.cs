using System;
using System.Collections.Generic;

namespace _00_Demo_EfCore.Models;

public partial class ProductsAboveAveragePrice
{
    public string ProductName { get; set; } = null!;

    public decimal? UnitPrice { get; set; }
}
