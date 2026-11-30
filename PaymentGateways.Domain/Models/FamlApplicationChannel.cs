using System;
using System.Collections.Generic;

namespace PaymentGateways.Domain.Models;

public partial class FamlApplicationChannel
{
    public int Id { get; set; }

    public string ChannelId { get; set; } = null!;

    public string ChannelName { get; set; } = null!;

    public string? Username { get; set; }

    public string? Password { get; set; }

    public DateTime? CreatedAt { get; set; }
}
