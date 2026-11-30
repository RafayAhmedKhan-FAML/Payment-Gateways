
using Newtonsoft.Json;

namespace PaymentGateways.Application.DTOs
{
    public class RaastP2MTokenResponseDto
    {
        public string? TokenExpiryDate { get; set; }
        public string? TokenIssueDate { get; set; }
        public string? Username { get; set; }
        public string? Token { get; set; }

        [JsonIgnore]
        public string? Message { get; set; }
    }

}
