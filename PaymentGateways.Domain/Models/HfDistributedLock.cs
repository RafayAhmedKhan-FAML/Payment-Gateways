using System;
using System.Collections.Generic;

namespace PaymentGateways.Domain.Models;

public partial class HfDistributedLock
{
    public string? Resource { get; set; }

    public DateTime? CreatedAt { get; set; }
}
