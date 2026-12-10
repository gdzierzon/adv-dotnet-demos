using System;
using System.Collections.Generic;

namespace _00_Demo_EfCore.Models;

public partial class OrderSubtotal
{
    public int OrderId { get; set; }

    public decimal? Subtotal { get; set; }
}
