using System;
using System.Collections.Generic;

namespace PaymentGateways.Domain.Models;

public partial class HfServer
{
    public string Id { get; set; } = null!;

    public string? Data { get; set; }

    public DateTime? LastHeartBeat { get; set; }
}
