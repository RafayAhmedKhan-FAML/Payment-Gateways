namespace PaymentGateways.Application.DTOs
{
    public class EmailSettings
    {
        public string ApiUrl { get; set; } = null!;
        public string FromEmail { get; set; } = null!;
        public string FromName { get; set; } = null!;
        public string ComplaintDeptRecipient { get; set; } = null!;
        public string CustomerServicesDeptRecipient { get; set; } = null!;
        public string DigitalDeptRecipient { get; set; } = null!;
    }
}
