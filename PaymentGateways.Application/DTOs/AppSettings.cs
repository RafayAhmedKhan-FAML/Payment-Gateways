namespace PaymentGateways.Application.DTOs
{
    public class AppSettings
    {
        public string EmailTemplate { get; set; } = null!;
        public string DfnSoapServicesBaseUrl { get; set; } = null!;
        public string DfnRestServicesBaseUrl { get; set; } = null!;
        public string CdcRaastServiceBaseUrl { get; set; } = null!;
        public string RaastP2MBaseUrl { get; set; } = null!;
        public string ShortCode { get; set; } = null!;
        public string Environment { get; set; } = null!;
    }
}
