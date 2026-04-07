using System;
using System.Collections.Generic;

namespace TicketVendorMachine.Models;

public partial class Destination
{
    public int DestId { get; set; }

    public string StationName { get; set; } = null!;

    public decimal Price { get; set; }
}
