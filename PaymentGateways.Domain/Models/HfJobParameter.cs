using System;
using System.Collections.Generic;

namespace PaymentGateways.Domain.Models;

public partial class HfJobParameter
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Value { get; set; }

    public int? JobId { get; set; }

    public virtual HfJob? Job { get; set; }
}
