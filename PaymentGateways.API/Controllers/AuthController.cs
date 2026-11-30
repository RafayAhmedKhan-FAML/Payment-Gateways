using PaymentGateways.Api.Filters;
using PaymentGateways.Application.DTOs;
using PaymentGateways.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace PaymentGateways.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [AntiXss]
    [ExceptionMask]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost]
        public async Task<IActionResult> GetToken(TokenDto req)
        {
            var result = await _authService.GetToken(req);
            return Ok(result);
        }

    }
}
