using PaymentGateways.Domain;
using System.ComponentModel.DataAnnotations;

namespace FaysalFundsWhatsapp.Application.DTOs
{
    public class GenerateRaastIbanDto
    {
        [Required]
        public string Cnic { get; set; }

        [Required]
        public string UnitHolderName { get; set; }

        [Required]
        public string FundCode { get; set; }

        [Required]
        public string FolioNo { get; set; }

        public bool SendEmail { get; set; } = false;

        [Required]
        public string FundName { get; set; }

        [Required]
        public string UnitHolderEmail { get; set; } 

    }
}
