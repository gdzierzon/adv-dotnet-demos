using System;
using System.Collections.Generic;

namespace _00_Demo_EfCore.Models;

public partial class AddressLookup
{
    public string City { get; set; } = null!;

    public string State { get; set; } = null!;

    public string Country { get; set; } = null!;

    public string Continent { get; set; } = null!;
}
