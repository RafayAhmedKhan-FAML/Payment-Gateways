using PaymentGateways.Domain;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PaymentGateways.Application.DTOs
{
    public class SaveRaastIban
    {
        public string PortfolioNo { get; set; }

        public string FundId { get; set; }

        public string Iban { get; set; }
    }
}
