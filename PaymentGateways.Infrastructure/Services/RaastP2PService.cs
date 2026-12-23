using FaysalFundsWhatsapp.Application.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PaymentGateways.Application;
using PaymentGateways.Application.DTOs;
using PaymentGateways.Application.Interfaces;
using PaymentGateways.Domain;
using PaymentGateways.Domain.Models;
using PaymentGateways.Infrastructure.Persistence;
using System.Text;
using System.Text.RegularExpressions;

namespace PaymentGateways.Infrastructure.Services
{
    public class RaastP2PService : IRaastP2PService
    {

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IIbanRepository _ibanRepository;
        private readonly ICdcRaastService _cdcRaastService;
        private readonly IOptions<AppSettings> _appSettings;
        private readonly IEmailService _emailService;
        private readonly PaymentGatewaysContext _context;
        private readonly HttpClient _httpClient;

        public RaastP2PService(IHttpContextAccessor httpContextAccessor, IIbanRepository ibanRepository,
                                ICdcRaastService cdcRaastService, IOptions<AppSettings> appSettings,
                                IEmailService emailService,
                                PaymentGatewaysContext context, HttpClient httpClient)
        {
            _httpContextAccessor = httpContextAccessor;
            _ibanRepository = ibanRepository;
            _cdcRaastService = cdcRaastService;
            _appSettings = appSettings;
            _emailService = emailService;
            _context = context;
            _httpClient = httpClient;
        }


        public async Task<AppResponse> GenerateIban(GenerateRaastIbanDto req)
        {
            try
            {
                var ip = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress?.ToString();
                var existingRecord = await _context.FamlFolioRaasts
                                        .FirstOrDefaultAsync(x => x.Foliono == req.FolioNo && x.Fundcode == req.FundCode);

                if (existingRecord != null)
                {
                    return new AppResponse
                    {
                        ResponseCode = Enums.ResponseCode.SUCCESS,
                        ResponseMessage = "Success",
                        ResponseDescription = "Data retrieved successfully.",
                        Data = new { Iban = existingRecord.Raastid }
                    };
                }

                var raastCredentials = await _context.FamlApplicationChannels
                                        .AsNoTracking()
                                        .FirstOrDefaultAsync(sa => sa.ChannelName.ToUpper() == Enums.ApplicationChannel.RAASTP2P);

                var cdcPayload = new GenerateIban
                {
                    UserId = raastCredentials?.Username,
                    Password = raastCredentials?.Password,
                    AmcId = "00025",
                    FundShortName = req.FundCode,
                    FolioNumber = req.FolioNo,
                    UnitHolderName = req.UnitHolderName.ToUpper(),
                    Cnic = Helpers.UnformatCnic(req.Cnic),
                    Reserved1 = "",
                    Reserved2 = "",
                    Reserved3 = ""
                };

                using (var client = new HttpClient())
                {
                    var jsonRequest = JsonConvert.SerializeObject(cdcPayload, new JsonSerializerSettings
                    {
                        ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver()
                    });
                    var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync($"{_appSettings.Value.RaastP2PBaseUrl}/generatePaymentID", content);
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    Logger.WriteLogInText(req.Cnic, _httpContextAccessor.HttpContext.Connection.RemoteIpAddress?.ToString(), jsonRequest, $"{_appSettings.Value.RaastP2PBaseUrl}/generatePaymentID", jsonResponse);
                    var cdcResult = JsonConvert.DeserializeObject<CdcPaymentResponse>(jsonResponse);

                    if (cdcResult?.ResponseCode == "00" && !string.IsNullOrEmpty(cdcResult.RaastIBAN))
                    {
                        var newRaastRecord = new FamlFolioRaast
                        {
                            Foliono = req.FolioNo,
                            Fundcode = req.FundCode,
                            Raastid = cdcResult.RaastIBAN,
                            RaastCreated = DateTime.UtcNow.AddHours(5)
                        };

                        string insertSql = @"INSERT INTO FAML_FOLIO_RAAST (RAAST_CREATED, FUNDCODE, FOLIONO, RAASTID) 
                                             VALUES ({0}, {1}, {2}, {3})";
                        await _context.Database.ExecuteSqlRawAsync(insertSql,
                            newRaastRecord.RaastCreated,
                            newRaastRecord.Fundcode,
                            newRaastRecord.Foliono,
                            newRaastRecord.Raastid);

                        await SaveRaastIbanToCore(new SaveRaastIban
                        {
                            PortfolioNo = req.FolioNo,
                            FundId = req.FundCode,
                            Iban = cdcResult.RaastIBAN
                        });

                        if (req.SendEmail)
                        {
                            _ = Task.Run(async () =>
                            {
                                await NotifyCustomer(req, newRaastRecord, req.UnitHolderEmail, ip, req.FundName);
                            });

                        }

                        return new AppResponse
                        {
                            ResponseCode = Enums.ResponseCode.SUCCESS,
                            ResponseMessage = "Success",
                            ResponseDescription = "Iban generated successfully.",
                            Data = new { Iban = cdcResult.RaastIBAN }
                        };
                    }
                }

                return new AppResponse { ResponseDescription = "Service Unavailable" };
            }
            catch (Exception ex)
            {
                _httpContextAccessor.HttpContext.Items["ExceptionDetails"] = $"Exception: {ex.Message} {ex.InnerException?.Message}";
                return new AppResponse
                {
                    ResponseCode = Enums.ResponseCode.EXCEPTION,
                    ResponseMessage = "Exception",
                };
            }
        }

        public async Task<AppResponse> GetExistingIbans(RaastExisitingIbanDto req)
        {
            try
            {

                var folioList = req.FolioNo
                               .Where(f => !string.IsNullOrWhiteSpace(f))
                               .Select(f => f.Trim())
                               .Distinct()
                               .ToList();

                var filteredData = await _context.FamlFolioRaasts
                            .AsNoTracking()
                            .Where(sa => folioList.Contains(sa.Foliono))
                            .Select(x => new
                            {
                                FolioNo = x.Foliono,
                                FundCode = x.Fundcode,
                                Iban = x.Raastid
                            })
                            .ToListAsync();

                if (!filteredData.Any())
                {
                    return new AppResponse
                    {
                        ResponseCode = Enums.ResponseCode.FAILURE,
                        ResponseMessage = "Failure",
                        ResponseDescription = "No data found."
                    };
                }

                return new AppResponse
                {
                    ResponseCode = Enums.ResponseCode.SUCCESS,
                    Data = filteredData,
                    ResponseMessage = "Success",
                    ResponseDescription = "Data retrieved successfully."
                };

            }
            catch (Exception ex)
            {
                _httpContextAccessor.HttpContext.Items["ExceptionDetails"] = $"Exception: {ex.Message} {ex.InnerException?.Message}";
                return new AppResponse
                {
                    ResponseCode = Enums.ResponseCode.EXCEPTION,
                    ResponseMessage = "Exception",
                };
            }
        }
        public async Task<AppResponse> SaveRaastIbanToCore(SaveRaastIban req)
        {
            try
            {
                var cnic = _httpContextAccessor.HttpContext?.User?.Claims.FirstOrDefault(c => c.Type == "Cnic")?.Value ?? "-";
                var jsonPayload = JsonConvert.SerializeObject(req);
                var httpContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_appSettings.Value.DfnRestServicesBaseUrl}/api/RAAST/save-iban", httpContent);
                var responseString = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<DfnSaveFolioResponse>(responseString);
                Logger.WriteLogInText(cnic, _httpContextAccessor?.HttpContext?.Connection.RemoteIpAddress?.ToString(), jsonPayload, $"{_appSettings.Value.DfnRestServicesBaseUrl}/api/RAAST/save-iban", responseString);

                if (response.IsSuccessStatusCode && result?.ResponseCode == "00")
                {
                    return new AppResponse
                    {
                        ResponseCode = Enums.ResponseCode.SUCCESS,
                        ResponseMessage = "Success",
                        ResponseDescription = "Iban saved successfully."
                    };
                }

                return new AppResponse { ResponseMessage = "Service Unavailable" };

            }
            catch (Exception ex)
            {
                _httpContextAccessor.HttpContext.Items["ExceptionDetails"] = $"Exception: {ex.Message} {ex.InnerException?.Message}";
                return new AppResponse
                {
                    ResponseCode = Enums.ResponseCode.EXCEPTION,
                    ResponseMessage = "Exception",
                };
            }
        }


        public async Task<bool> NotifyCustomer(GenerateRaastIbanDto req, FamlFolioRaast data, string unitHolderEmail, string ip, string fundName)
        {
            try
            {

                string subject = "Faysal Funds x RAAST - RAAST ID";
                string body = string.Empty;

                #region Template Building

                string EmailTemplate = _appSettings.Value.EmailTemplate + "RaastIban.html";

                body = await File.ReadAllTextAsync(EmailTemplate);
                body = body.Replace("{FolioNo}", req.FolioNo);
                body = body.Replace("{FundName}", fundName);
                body = body.Replace("{RaastIban}", data.Raastid);

                #endregion

                await _emailService.Send(unitHolderEmail, "", subject, body, req.Cnic, ip);
                return true;
            }
            catch (Exception ex)
            {
                Logger.WriteLogInText(req.Cnic, ip, "EmailService", "SendEmail", ex.Message);
                return false;
            }
        }

    }
}

