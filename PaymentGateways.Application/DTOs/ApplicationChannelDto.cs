using PaymentGateways.Domain;

namespace PaymentGateways.Application.DTOs
{
    public class ApplicationChannelDto
    {
        public string ChannelId { get; set; }
        public string ChannelName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}
