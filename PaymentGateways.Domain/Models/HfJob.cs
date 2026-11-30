using System;
using System.Collections.Generic;

namespace PaymentGateways.Domain.Models;

public partial class HfJob
{
    public int Id { get; set; }

    public int? StateId { get; set; }

    public string? StateName { get; set; }

    public string? InvocationData { get; set; }

    public string? Arguments { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? ExpireAt { get; set; }

    public virtual ICollection<HfJobParameter> HfJobParameters { get; set; } = new List<HfJobParameter>();

    public virtual ICollection<HfJobQueue> HfJobQueues { get; set; } = new List<HfJobQueue>();

    public virtual ICollection<HfJobState> HfJobStates { get; set; } = new List<HfJobState>();
}
