using PaymentGateways.Api.Filters;
using PaymentGateways.Application.DTOs;
using PaymentGateways.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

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
        public RaastController(IRaastP2MService raastP2MService)
        {
            _raastP2MService = raastP2MService;
        }

        [HttpPost]
        public async Task<IActionResult> TitleFetch(TitleFetchDto req)
        {
            var result = await _raastP2MService.TitleFetch(req);
            return Ok(result);
        }

    }
}
