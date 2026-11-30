using System;
using System.Collections.Generic;

namespace PaymentGateways.Domain.Models;

public partial class HfHash
{
    public int Id { get; set; }

    public string? Key { get; set; }

    public string? Value { get; set; }

    public DateTime? ExpireAt { get; set; }

    public string? Field { get; set; }
}
