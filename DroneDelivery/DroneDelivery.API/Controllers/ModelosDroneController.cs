using DroneDelivery.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace DroneDelivery.API.Controllers
{
    [ApiController]
    [Route("api/modelos-drone")]
    public class ModelosDroneController : ControllerBase
    {
        private readonly IModeloDroneService _modeloDroneService;
        public ModelosDroneController(IModeloDroneService modeloDroneService) { _modeloDroneService = modeloDroneService; }

        [HttpGet]
        public async Task<IActionResult> ObterTodos()
        {
            var modelos = await _modeloDroneService.ObterTodosAsync();
            return Ok(modelos);
        }
    }
}