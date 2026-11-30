using Microsoft.AspNetCore.Mvc;
using PaymentGateways.Application.DTOs;
using PaymentGateways.Domain.Models;

namespace PaymentGateways.Application.Interfaces
{
    public interface IIbanRepository
    {
        Task<FetchedTitleDto> CheckIban(TitleFetchDto request);
        Task SaveIban(RaastIbanTitle record);
        Task<DTOs.RaastIbanRequest?> GetIbanRequest(string cnic, string iban);
        Task UpsertIbanRequest(DTOs.RaastIbanRequest row);
        Task<DTOs.RaastIbanRequest?> GetByRequestId(string requestId);
        Task<List<string>> GetPendingRequestIds();
        Task UpdateVerifyStatus(string requestId, string status, string? desc, DateTime? statusDt,
                                string? finalPairingStatus, string? code, string? detail);
        Task RecordVerifyFailure(string requestId, string? code, string? detail);
        Task<List<string>> GetPendingRequestIds(int maxAttempts);
    }
}
