using FaysalFundsWhatsapp.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaymentGateways.Api.Filters;
using PaymentGateways.Application.DTOs;
using PaymentGateways.Application.Interfaces;

namespace PaymentGateways.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [AntiXss]
    [ExceptionMask]
    public class RaastController : ControllerBase
    {
        private readonly IRaastP2MService _raastP2MService;
        private readonly IRaastP2PService _raastP2PService;
        public RaastController(IRaastP2MService raastP2MService, IRaastP2PService raastP2PService)
        {
            _raastP2MService = raastP2MService;
            _raastP2PService = raastP2PService;
        }


        [HttpPost]
        public async Task<IActionResult> GenerateIban(GenerateRaastIbanDto req)
        {
            var result = await _raastP2PService.GenerateIban(req);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> GetExistingIbans(RaastExisitingIbanDto req)
        {
            var result = await _raastP2PService.GetExistingIbans(req);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> TitleFetch(TitleFetchDto req)
        {
            var result = await _raastP2MService.TitleFetch(req);
            return Ok(result);
        }

    }
}
