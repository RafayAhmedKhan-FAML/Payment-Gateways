using System;
using System.Collections.Generic;

namespace PaymentGateways.Domain.Models;

public class RaastIbanTitle
{
    public long Id { get; set; }
    public string Cnic { get; set; }
    public string Iban { get; set; }
    public string Title { get; set; }
    public string? PairingStatus { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
