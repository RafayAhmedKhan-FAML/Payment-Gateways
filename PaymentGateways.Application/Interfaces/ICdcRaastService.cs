using PaymentGateways.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace PaymentGateways.Application.Interfaces
{
    public interface ICdcRaastService
    {
        Task<AppResponse> TitleFetch(TitleFetchDto request);
        Task<AppResponse> VerifyPairing(string requestId);
    }
}
