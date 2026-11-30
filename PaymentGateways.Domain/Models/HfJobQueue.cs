using System;
using System.Collections.Generic;

namespace PaymentGateways.Domain.Models;

public partial class HfJobQueue
{
    public int Id { get; set; }

    public int? JobId { get; set; }

    public string? Queue { get; set; }

    public DateTime? FetchedAt { get; set; }

    public string? FetchToken { get; set; }

    public virtual HfJob? Job { get; set; }
}
