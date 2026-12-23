using PaymentGateways.Domain;

namespace PaymentGateways.Application.DTOs
{
    public class GenerateIban
    {
        public string UserId { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string AmcId { get; set; } = null!;
        public string FundShortName { get; set; } = null!;
        public string FolioNumber { get; set; } = null!;
        public string UnitHolderName { get; set; } = null!;
        public string Cnic { get; set; } = null!;
        public string Reserved1 { get; set; } = "";
        public string Reserved2 { get; set; } = "";
        public string Reserved3 { get; set; } = "";
    }

    public class CdcPaymentResponse
    {
        public string RaastIBAN { get; set; } = string.Empty;
        public string ResponseCode { get; set; } = string.Empty;
        public string ResponseStatus { get; set; } = string.Empty;
    }
}
