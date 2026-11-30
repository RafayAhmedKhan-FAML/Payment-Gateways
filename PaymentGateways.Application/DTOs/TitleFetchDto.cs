using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace PaymentGateways.Application.DTOs
{
    public class TitleFetchDto
    {
        public string Cnic { get; set; } = null!;
        public string Iban { get; set; } = null!;
    }

    public class FetchedTitleDto
    {
        public string Cnic { get; set; } = null!;
        public string Iban { get; set; } = null!;
        public string Title { get; set; } = null!;
    }
}
