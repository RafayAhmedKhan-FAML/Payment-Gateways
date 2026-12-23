using System;
using System.Collections.Generic;

namespace PaymentGateways.Domain.Models;

public partial class FamlFolioRaast
{
    public DateTime? RaastCreated { get; set; }

    public string? RaastChannel { get; set; }

    public string? Fundcode { get; set; }

    public string? Foliono { get; set; }

    public string? Raastid { get; set; }
}
