using PaymentGateways.Domain;
using System.ComponentModel.DataAnnotations;

namespace FaysalFundsWhatsapp.Application.DTOs
{
    public class DfnSaveFolioResponse
    {
        public string ResponseCode { get; set; } 
        public string ResponseStatus { get; set; } 
    }
}
