using System;
using System.Collections.Generic;

namespace PaymentGateways.Domain.Models;

public partial class HfSet
{
    public int Id { get; set; }

    public string? Key { get; set; }

    public string? Value { get; set; }

    public decimal? Score { get; set; }

    public DateTime? ExpireAt { get; set; }
}
