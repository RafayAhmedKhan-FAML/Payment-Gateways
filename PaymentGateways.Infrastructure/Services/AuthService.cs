using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Oracle.ManagedDataAccess.Client;
using PaymentGateways.Application.DTOs;
using PaymentGateways.Application.Interfaces;
using PaymentGateways.Infrastructure.Persistence;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PaymentGateways.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly PaymentGatewaysContext _context;
        private readonly string _connectionString;
        public AuthService(IConfiguration configuration, PaymentGatewaysContext context)
        {
            _configuration = configuration;
            _context = context;
            _connectionString = configuration.GetConnectionString("CS")!;
        }
        private IDbConnection CreateConnection() => new OracleConnection(_connectionString);


        public async Task<TokenResponseDto> GetToken(TokenDto request)
        {
            var channel = await GetCredentials(request.Channel);
            if (channel is null)
            {
                return new TokenResponseDto
                {
                    Response = "Failure",
                    ResponseDescription = "Invalid Channel",
                    AccessToken = "",
                    ExpiresIn = "0",
                    ResponseCode = "01"
                };

            }

            if (request.UserName != channel.UserName || request.Password != channel.Password)
            {
                return new TokenResponseDto
                {
                    Response = "Failure",
                    ResponseDescription = "Invalid Credentials",
                    AccessToken = "",
                    ExpiresIn = "0",
                    ResponseCode = "01"
                };
            }

            var secretKey = _configuration["Jwt:Key"];
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];
            var expiryInMinutes = double.Parse(_configuration["Jwt:ExpiresInMinutes"] ?? "5");

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(secretKey!);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, request.UserName),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim("iat_custom", DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString())
                }),
                Expires = DateTime.UtcNow.AddMinutes(expiryInMinutes),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var jwtToken = tokenHandler.WriteToken(token);

            return await Task.FromResult(new TokenResponseDto
            {
                Response = "Success",
                ResponseDescription = "",
                AccessToken = jwtToken,
                ExpiresIn = (expiryInMinutes * 60).ToString("F1"),
                ResponseCode = "00"
            });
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

    }
}

