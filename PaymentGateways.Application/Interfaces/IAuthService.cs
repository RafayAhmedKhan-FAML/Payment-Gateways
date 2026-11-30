using PaymentGateways.Application.DTOs;

namespace PaymentGateways.Application.Interfaces
{
    public interface IAuthService
    {
        Task<TokenResponseDto> GetToken(TokenDto req);
    }
}
