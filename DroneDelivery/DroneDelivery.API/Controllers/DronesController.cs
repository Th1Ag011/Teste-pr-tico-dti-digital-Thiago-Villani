using DroneDelivery.Application.Dtos.Request;
using DroneDelivery.Application.Dtos.Response;
using DroneDelivery.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DroneDelivery.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DronesController : ControllerBase
    {
        private readonly IDroneService _droneService;

        public DronesController(IDroneService droneService)
        {
            _droneService = droneService;
        }

        [HttpGet]
        public async Task<IActionResult> ObterTodos()
        {
            var drones = await _droneService.ObterTodosAsync();
            return Ok(drones);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> ObterDronePorId(Guid id)
        {
            var drone = await _droneService.ObterPorIdAsync(id);
            if (drone == null)
            {
                return NotFound();
            }
            return Ok(drone);
        }

        [HttpGet("disponiveis")]
        public async Task<IActionResult> ObterDronesDisponiveis()
        {
            var drones = await _droneService.ObterDronesDisponiveisAsync();
            return Ok(drones);
        }

        [HttpPost]
        [ProducesResponseType(typeof(DroneResponse), 201)]
        [ProducesResponseType(typeof(string), 400)]
        public async Task<IActionResult> CriarDrone([FromBody] DroneRequest droneRequest)
        {
            if (!ModelState.IsValid) 
                return BadRequest(ModelState);

            var resultado = await _droneService.AdicionarAsync(droneRequest);
            if (!resultado.Sucesso) 
                return BadRequest(resultado.Mensagem);

            return CreatedAtAction(nameof(ObterDronePorId), new { id = resultado.Dados.Id }, resultado.Dados);
        }
    }
}
