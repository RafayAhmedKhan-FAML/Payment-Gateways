using PaymentGateways.Domain;

namespace PaymentGateways.Application.DTOs
{
    public class AppResponse
    {
        public string ResponseCode { get; set; } = Enums.ResponseCode.FAILURE;
        public string ResponseMessage { get; set; } = "Failure";
        public string? ResponseDescription { get; set; } = "Something went wrong.";
        public object? Data { get; set; } 
    }

    public class BehtariAppResponse
    {
        public string ResponseCode { get; set; } = "01";
        public string ResponseMessage { get; set; } = "Failure";
        public string? ResponseDescription { get; set; } = "Something went wrong.";
    }
}
