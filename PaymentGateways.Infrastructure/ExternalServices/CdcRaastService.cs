using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Oracle.ManagedDataAccess.Client;
using PaymentGateways.Application;
using PaymentGateways.Application.DTOs;
using PaymentGateways.Application.Interfaces;
using PaymentGateways.Domain;
using System.Data;


namespace PaymentGateways.Infrastructure.ExternalServices
{
    public class CdcRaastService : ICdcRaastService
    {
        private readonly IOptions<AppSettings> _appSettings;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly HttpClient _httpClient;
        private readonly string _connectionString;
        private readonly IConfiguration _configuration;

        public CdcRaastService(IOptions<AppSettings> appSettings, IHttpContextAccessor httpContextAccessor,
            HttpClient httpClient, IConfiguration configuration)
        {
            _appSettings = appSettings;
            _httpContextAccessor = httpContextAccessor;
            _httpClient = httpClient;
            _configuration = configuration;
            _connectionString = configuration.GetConnectionString("CS")!;
        }
        private IDbConnection CreateConnection() => new OracleConnection(_connectionString);

        public async Task<AppResponse> TitleFetch(TitleFetchDto request)
        {
            var callbackUrl = $"{_appSettings.Value.RaastP2MBaseUrl}/RaastP2MServices/amc/instructions/getIbanDetails";
            var requestId = $"FAYFUN{DateTime.Now:yyyyMMddHHmmss}{Random.Shared.Next(0, 100000):D5}";

            var payload = new GetIbanDetailsDto()
            {
                RequestId = requestId,
                ShortCode = _appSettings.Value.ShortCode,
                Cnic = request.Cnic,
                Iban = request.Iban,
                Reserved1 = string.Empty,
                Reserved2 = string.Empty,
                Reserved3 = string.Empty,
            };
            var requestJson = JsonConvert.SerializeObject(payload);

            try
            {
                var tokenResponse = await GetToken("RaastP2M");
                if (tokenResponse == null || string.IsNullOrEmpty(tokenResponse.Token))
                {
                    return new AppResponse
                    {
                        ResponseCode = Enums.ResponseCode.FAILURE,
                        ResponseMessage = "Title Fetch Failed: Unable to acquire Access Token."
                    };
                }

                var jsonRequest = JsonConvert.SerializeObject(payload, new JsonSerializerSettings
                {
                    ContractResolver = new CamelCasePropertyNamesContractResolver()
                });

                using var requestMessage = new HttpRequestMessage(HttpMethod.Post, callbackUrl)
                {
                    Content = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json")
                };

                var authValue = tokenResponse.Token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                    ? tokenResponse.Token
                    : $"Bearer {tokenResponse.Token}";
                requestMessage.Headers.TryAddWithoutValidation("Authorization", authValue);

                var response = await _httpClient.SendAsync(requestMessage);
                var responseContent = await response.Content.ReadAsStringAsync();

                Logger.WriteLogInText("RaastP2M", _httpContextAccessor.HttpContext.Connection.RemoteIpAddress?.ToString(), requestJson, callbackUrl, responseContent);

                if (!response.IsSuccessStatusCode)
                {
                    return new AppResponse
                    {
                        ResponseCode = Enums.ResponseCode.FAILURE,
                        ResponseMessage = $"Title Fetch Failed: HTTP {(int)response.StatusCode}",
                        ResponseDescription = responseContent
                    };
                }

                var result = JsonConvert.DeserializeObject<GetIbanDetailsResponseDto>(responseContent);
                if (result == null)
                {
                    return new AppResponse
                    {
                        ResponseCode = Enums.ResponseCode.FAILURE,
                        ResponseMessage = "Title Fetch Failed: Empty response."
                    };
                }

                var responseCode = result.ResponseCode?.Trim();
                var responseDetails = result.ResponseCodeDetails?.Trim();

                if (responseCode == "00")
                {
                    return new AppResponse
                    {
                        ResponseCode = Enums.ResponseCode.SUCCESS,
                        ResponseMessage = "Success",
                        Data = new IbanTitleResult
                        {
                            RequestId = requestId,
                            IbanTitle = result.ResponsePayLoad?.IbanTitle,
                            PairingStatus = result.ResponsePayLoad?.PairingStatus,
                            ResponseCode = responseCode,
                            ResponseCodeDetails = responseDetails
                        }
                    };
                }

                return new AppResponse
                {
                    ResponseCode = Enums.ResponseCode.FAILURE,
                    ResponseMessage = $"Title Fetch Failed: {responseCode}",
                    ResponseDescription = responseDetails
                };
            }
            catch (Exception ex)
            {
                Logger.WriteLogInText("RaastP2M", _httpContextAccessor.HttpContext.Connection.RemoteIpAddress?.ToString(), requestJson, callbackUrl, ex.Message + Environment.NewLine + ex.InnerException);
                return new AppResponse
                {
                    ResponseCode = Enums.ResponseCode.FAILURE,
                    ResponseMessage = ex.Message + Environment.NewLine + ex.InnerException
                };
            }
        }


        public async Task<AppResponse> VerifyPairing(string requestId)
        {
            var url = $"{_appSettings.Value.RaastP2MBaseUrl}/RaastP2MServices/Intermediary/instructions/getRequestStatus";

            var payload = new GetRequestStatusDto
            {
                RequestId = requestId,
                ShortCode = _appSettings.Value.ShortCode
            };
            var requestJson = JsonConvert.SerializeObject(payload);

            try
            {
                var tokenResponse = await GetToken("RaastP2M");
                if (tokenResponse == null || string.IsNullOrEmpty(tokenResponse.Token))
                {
                    return new AppResponse
                    {
                        ResponseCode = Enums.ResponseCode.FAILURE,
                        ResponseMessage = "Verify Pairing Failed: Unable to acquire Access Token."
                    };
                }

                var jsonRequest = JsonConvert.SerializeObject(payload, new JsonSerializerSettings
                {
                    ContractResolver = new CamelCasePropertyNamesContractResolver()
                });

                using var requestMessage = new HttpRequestMessage(HttpMethod.Post, url)
                {
                    Content = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json")
                };

                var authValue = tokenResponse.Token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                    ? tokenResponse.Token
                    : $"Bearer {tokenResponse.Token}";
                requestMessage.Headers.TryAddWithoutValidation("Authorization", authValue);

                var response = await _httpClient.SendAsync(requestMessage);
                var responseContent = await response.Content.ReadAsStringAsync();

                Logger.WriteLogInText("RaastP2M", _httpContextAccessor?.HttpContext?.Connection?.RemoteIpAddress?.ToString(), requestJson, url, responseContent);

                if (!response.IsSuccessStatusCode)
                {
                    return new AppResponse
                    {
                        ResponseCode = Enums.ResponseCode.FAILURE,
                        ResponseMessage = $"Verify Pairing Failed: HTTP {(int)response.StatusCode}",
                        ResponseDescription = responseContent
                    };
                }

                var result = JsonConvert.DeserializeObject<GetRequestStatusResponseDto>(responseContent);
                if (result == null)
                {
                    return new AppResponse
                    {
                        ResponseCode = Enums.ResponseCode.FAILURE,
                        ResponseMessage = "Verify Pairing Failed: Empty response."
                    };
                }

                var responseCode = result.ResponseCode?.Trim();
                var details = result.ResponseCodeDetails?.Trim();

                if (responseCode == "00" && !string.IsNullOrWhiteSpace(result.ResponsePayLoad?.Status))
                {
                    DateTime? statusDt = null;
                    if (DateTime.TryParseExact(result.ResponsePayLoad.StatusDateTime?.Trim(), "dd/MM/yyyy HH:mm:ss",
                            System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None, out var parsed))
                    {
                        statusDt = parsed;
                    }

                    return new AppResponse
                    {
                        ResponseCode = Enums.ResponseCode.SUCCESS,
                        ResponseMessage = "Success",
                        Data = new PairingStatusResult
                        {
                            Status = result.ResponsePayLoad.Status.Trim(),
                            StatusDescription = result.ResponsePayLoad.StatusDescription?.Trim(),
                            StatusDateTime = statusDt,
                            ResponseCode = responseCode,
                            ResponseCodeDetails = details
                        }
                    };
                }

                return new AppResponse
                {
                    ResponseCode = Enums.ResponseCode.FAILURE,
                    ResponseMessage = "Failure",
                    ResponseDescription = details,
                    Data = new PairingStatusResult { ResponseCode = responseCode, ResponseCodeDetails = details }
                };
            }
            catch (Exception ex)
            {
                Logger.WriteLogInText("RaastP2M", "", requestJson, url, ex.Message + Environment.NewLine + ex.InnerException);
                return new AppResponse
                {
                    ResponseMessage = ex.Message
                };
            }
        }

        #region Helper Method
        public async Task<RaastP2MTokenResponseDto> GetToken(string channel)
        {
            var url = $"{_appSettings.Value.RaastP2MBaseUrl}/RaastP2MServices/auth/token";

            var shortCode = _appSettings.Value.ShortCode;
            var channelInfo = await GetCredentials(channel);

            var formData = new Dictionary<string, string>
            {
                ["userId"] = channelInfo.UserName,
                ["password"] = channelInfo.Password,
                ["shortCode"] = shortCode
            };

            try
            {
                using var content = new FormUrlEncodedContent(formData);
                var response = await _httpClient.PostAsync(url, content);

                var responseContent = await response.Content.ReadAsStringAsync();

                Logger.WriteLogInText("RaastP2M", "", JsonConvert.SerializeObject(formData), url, responseContent);

                if (!response.IsSuccessStatusCode)
                {
                    return new RaastP2MTokenResponseDto
                    {
                        Message = $"Token request failed: HTTP {(int)response.StatusCode} - {responseContent}"
                    };
                }

                var result = JsonConvert.DeserializeObject<RaastP2MTokenResponseDto>(responseContent);
                if (result == null || string.IsNullOrWhiteSpace(result.Token))
                {
                    return new RaastP2MTokenResponseDto { Message = "Token request failed: Empty or invalid token response." };
                }

                return new RaastP2MTokenResponseDto { Token = result.Token };
            }
            catch (Exception ex)
            {
                Logger.WriteLogInText("RaastP2M", "", JsonConvert.SerializeObject(formData), url, ex.Message + Environment.NewLine + ex.InnerException);
                return new RaastP2MTokenResponseDto { Message = ex.Message + Environment.NewLine + ex.InnerException };
            }
        }

        public async Task<ApplicationChannelDto> GetCredentials(string channelName)
        {
            using var connection = CreateConnection();

            string query = @"SELECT * FROM FAML_APPLICATION_CHANNELS WHERE CHANNEL_NAME = :ChannelName";

            var data = await connection.QueryFirstOrDefaultAsync<ApplicationChannelDto>(
                query,
                new { ChannelName = channelName }
            );

            return data;
        }

        #endregion

    }
}
