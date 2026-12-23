using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PaymentGateways.Application.DTOs;
using PaymentGateways.Application.Interfaces;
using PaymentGateways.Domain;
using PaymentGateways.Domain.Models;
using System.Text.RegularExpressions;

namespace PaymentGateways.Infrastructure.Services
{
    public class RaastP2MService : IRaastP2MService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IIbanRepository _ibanRepository;
        private readonly ICdcRaastService _cdcRaastService;
        private readonly IOptions<AppSettings> _appSettings;

        public RaastP2MService(IHttpContextAccessor httpContextAccessor, IIbanRepository ibanRepository,
                                ICdcRaastService cdcRaastService, IOptions<AppSettings> appSettings)
        {
            _httpContextAccessor = httpContextAccessor;
            _ibanRepository = ibanRepository;
            _cdcRaastService = cdcRaastService;
            _appSettings = appSettings;
        }

        public async Task<AppResponse> TitleFetch([FromBody] TitleFetchDto request)
        {
            try
            {
                if (request == null)
                {
                    return new AppResponse
                    {
                        ResponseMessage = "Invalid request.",
                        ResponseDescription = "Request body is empty."
                    };
                }

                var cleanCnic = (request.Cnic ?? string.Empty).Replace("-", "").Replace(" ", "").Trim();
                var cleanIban = (request.Iban ?? string.Empty).Replace(" ", "").Trim().ToUpperInvariant();

                if (!Regex.IsMatch(cleanCnic, @"^\d{13}$"))
                {
                    return new AppResponse
                    {
                        ResponseMessage = "Invalid CNIC.",
                        ResponseDescription = "CNIC must be 13 digits."
                    };
                }

                if (!Regex.IsMatch(cleanIban, @"^PK\d{2}[A-Z0-9]{20}$"))
                {
                    return new AppResponse
                    {
                        ResponseMessage = "Invalid IBAN.",
                        ResponseDescription = "IBAN format is incorrect."
                    };
                }

                request.Cnic = cleanCnic;
                request.Iban = cleanIban;

                var existing = await _ibanRepository.GetIbanRequest(cleanCnic, cleanIban);
                if (existing != null && !string.IsNullOrWhiteSpace(existing.IbanTitle))
                {
                    return new AppResponse
                    {
                        ResponseCode = Enums.ResponseCode.SUCCESS,
                        ResponseMessage = "Success",
                        ResponseDescription = string.Empty,
                        Data = new
                        {
                            Cnic = existing.Cnic,
                            Iban = existing.Iban,
                            Title = existing.IbanTitle,
                            PairingStatus = existing.VerifyStatus ?? existing.PairingStatus
                        }
                    };
                }

                var fetchTitle = await _cdcRaastService.TitleFetch(request);

                if (fetchTitle.ResponseCode == Enums.ResponseCode.SUCCESS
                    && fetchTitle.Data is IbanTitleResult titleResult
                    && !string.IsNullOrWhiteSpace(titleResult.IbanTitle))
                {
                    await _ibanRepository.UpsertIbanRequest(new Application.DTOs.RaastIbanRequest
                    {
                        RequestId = titleResult.RequestId,
                        ShortCode = _appSettings.Value.ShortCode,
                        Cnic = cleanCnic,
                        Iban = cleanIban,
                        IbanTitle = titleResult.IbanTitle,
                        PairingStatus = titleResult.PairingStatus,
                        LastResponseCode = titleResult.ResponseCode,
                        LastResponseDetail = titleResult.ResponseCodeDetails
                    });

                    return new AppResponse
                    {
                        ResponseCode = Enums.ResponseCode.SUCCESS,
                        ResponseMessage = "Title Fetched Successfully.",
                        ResponseDescription = string.Empty,
                        Data = new
                        {
                            Cnic = cleanCnic,
                            Iban = cleanIban,
                            Title = titleResult.IbanTitle,
                            PairingStatus = titleResult.PairingStatus
                        }
                    };
                }

                return new AppResponse
                {
                    ResponseCode = Enums.ResponseCode.FAILURE,
                    ResponseMessage = "Failure",
                    ResponseDescription = fetchTitle.ResponseDescription ?? fetchTitle.ResponseMessage
                };
            }
            catch (Exception ex)
            {
                _httpContextAccessor.HttpContext.Items["ExceptionDetails"] = $"Exception: {ex}";
                return new AppResponse { };
            }
        }
    }
}

