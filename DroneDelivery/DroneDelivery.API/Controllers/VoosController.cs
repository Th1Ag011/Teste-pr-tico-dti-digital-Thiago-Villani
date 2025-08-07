using DroneDelivery.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DroneDelivery.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VoosController : ControllerBase
    {
        private readonly IVooService _vooService;

        public VoosController(IVooService vooService)
        {
            _vooService = vooService;
        }

        [HttpPost("alocar")]
        public async Task<IActionResult> AlocarPedidos()
        {
            var resultado = await _vooService.AlocarPedidosEmVooAsync();

            if (!resultado.Sucesso)
            {
                return BadRequest(resultado);
            }

            return Ok(resultado);
        }
    }
}
