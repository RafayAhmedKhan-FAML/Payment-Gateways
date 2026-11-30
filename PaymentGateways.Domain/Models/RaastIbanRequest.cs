using System;
using System.Collections.Generic;

namespace PaymentGateways.Domain.Models;

public class RaastIbanRequest
{
    public long Id { get; set; }
    public string RequestId { get; set; }
    public string ShortCode { get; set; }
    public string Cnic { get; set; }
    public string Iban { get; set; }

    // getIbanDetails
    public string? IbanTitle { get; set; }
    public string? PairingStatus { get; set; }

    // ibanVerification
    public string? VerifyStatus { get; set; }
    public string? VerifyStatusDesc { get; set; }
    public DateTime? VerifyStatusDt { get; set; }
    public DateTime? VerifyCheckedAt { get; set; }
    public int VerifyAttempts { get; set; }

    public string? LastResponseCode { get; set; }
    public string? LastResponseDetail { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

}
