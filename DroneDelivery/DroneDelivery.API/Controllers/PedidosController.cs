using DroneDelivery.Application.Dtos.Request;
using DroneDelivery.Application.Dtos.Response;
using DroneDelivery.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DroneDelivery.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly IPedidoService _pedidoService;

        public PedidosController(IPedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        [HttpPost]
        public async Task<IActionResult> CriarPedido([FromBody] PedidoRequest pedidoRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var resultado = await _pedidoService.AdicionarAsync(pedidoRequest);

            if (!resultado.Sucesso)
            {
                return BadRequest(resultado.Mensagem);
            }

            return CreatedAtAction(nameof(ObterPedidoPorId), new { id = resultado.Dados.Id }, resultado.Dados);
        }


        [HttpGet("{id:guid}")]
        public async Task<IActionResult> ObterPedidoPorId(Guid id)
        {
            var pedido = await _pedidoService.ObterPorIdAsync(id);

            if (pedido == null)
            {
                return NotFound();
            }

            return Ok(pedido);
        }

        [HttpGet]
        public async Task<IActionResult> ObterTodos()
        {
            var pedidos = await _pedidoService.ObterTodosAsync();
            return Ok(pedidos);
        }
    }
}
