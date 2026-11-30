using System;
using System.Collections.Generic;

namespace PaymentGateways.Domain.Models;

public partial class HfAggregatedCounter
{
    public int Id { get; set; }

    public string? Key { get; set; }

    public int? Value { get; set; }

    public DateTime? ExpireAt { get; set; }
}
