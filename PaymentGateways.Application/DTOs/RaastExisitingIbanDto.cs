using System.ComponentModel.DataAnnotations;

namespace PaymentGateways.Application.DTOs
{
    public class RaastExisitingIbanDto
    {
        [Required]
        public List<string> FolioNo { get; set; }
    }
}
