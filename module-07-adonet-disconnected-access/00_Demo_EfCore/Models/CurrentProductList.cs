using System;
using System.Collections.Generic;

namespace _00_Demo_EfCore.Models;

public partial class CurrentProductList
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;
}
