using System;
using System.Collections.Generic;

namespace PaymentGateways.Domain.Models;

public partial class HfJobState
{
    public int Id { get; set; }

    public int? JobId { get; set; }

    public string? Name { get; set; }

    public string? Reason { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? Data { get; set; }

    public virtual HfJob? Job { get; set; }
}
