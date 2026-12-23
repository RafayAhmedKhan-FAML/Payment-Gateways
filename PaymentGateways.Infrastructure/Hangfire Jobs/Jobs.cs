using Hangfire;
using Microsoft.AspNetCore.Http;
using PaymentGateways.Application;
using PaymentGateways.Application.DTOs;
using PaymentGateways.Application.Interfaces;
using PaymentGateways.Domain;
using PaymentGateways.Domain.Models;
using PaymentGateways.Infrastructure.Services;

namespace PaymentGateways.Infrastructure.Hangfire_Jobs
{
    public class Jobs
    {
        private readonly ICdcRaastService _cdcRaastService;
        private readonly IIbanRepository _ibanRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string Verified = "PAIRING_VERIFIED";
        private const int MaxAttempts = 288;

        //private static readonly HashSet<string> OtherFinalStatuses = new(StringComparer.OrdinalIgnoreCase)
        //{
        //    // "PAIRING_REJECTED", "PAIRING_FAILED"
        //};
        public Jobs(ICdcRaastService cdcRaastService, IIbanRepository ibanRepository, 
                     IHttpContextAccessor httpContextAccessor)
        {
            _cdcRaastService = cdcRaastService;
            _ibanRepository = ibanRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        [DisableConcurrentExecution(timeoutInSeconds: 300)]
        [AutomaticRetry(Attempts = 0)]  
        public async Task VerifyPendingPairingStatus()
        {
            var requestIds = await _ibanRepository.GetPendingRequestIds(MaxAttempts);
            if (requestIds.Count == 0) return;

            int verified = 0, stillPending = 0, failed = 0;

            foreach (var requestId in requestIds)
            {
                try
                {
                    var response = await _cdcRaastService.VerifyPairing(requestId);

                    if (response.ResponseCode == Enums.ResponseCode.SUCCESS && response.Data is PairingStatusResult r)
                    {
                        var isVerified = string.Equals(r.Status, Verified, StringComparison.OrdinalIgnoreCase);
                        var isFinal = isVerified /*|| OtherFinalStatuses.Contains(r.Status)*/;

                        await _ibanRepository.UpdateVerifyStatus(
                            requestId, r.Status, r.StatusDescription, r.StatusDateTime,
                            isFinal ? r.Status : null,     
                            r.ResponseCode, r.ResponseCodeDetails);

                        if (isVerified) verified++; else stillPending++;
                    }
                    else
                    {
                        var failure = response.Data as PairingStatusResult;
                        await _ibanRepository.RecordVerifyFailure(
                            requestId,
                            failure?.ResponseCode,
                            failure?.ResponseCodeDetails ?? response.ResponseDescription ?? response.ResponseMessage);
                        failed++;
                    }
                }
                catch (Exception ex)
                {
                    failed++;
                    Logger.WriteLogInText("Hangfire", _httpContextAccessor?.HttpContext?.Connection?.RemoteIpAddress?.ToString(), "", "Process Pending Account Approvals Job", ex.Message + Environment.NewLine + ex.InnerException);
                }
            }
        }
    }
}
