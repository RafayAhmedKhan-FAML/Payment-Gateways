using FaysalFundsWhatsapp.Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using PaymentGateways.Application.DTOs;

namespace PaymentGateways.Application.Interfaces
{
    public interface IRaastP2PService
    {
        Task<AppResponse> GenerateIban(GenerateRaastIbanDto req);
        Task<AppResponse> GetExistingIbans(RaastExisitingIbanDto req);
    }
}
