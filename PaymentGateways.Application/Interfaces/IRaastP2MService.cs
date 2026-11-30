using PaymentGateways.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace PaymentGateways.Application.Interfaces
{
    public interface IRaastP2MService
    {
        Task<AppResponse> TitleFetch([FromBody] TitleFetchDto request);
    }
}
