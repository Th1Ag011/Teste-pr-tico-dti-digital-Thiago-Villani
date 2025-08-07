using DroneDelivery.Application.Dtos.Request;
using DroneDelivery.Application.Dtos.Response;
using DroneDelivery.Application.Interfaces;
using DroneDelivery.Domain.Entities;
using DroneDelivery.Domain.Interfaces;
using Mapster; 

namespace DroneDelivery.Application.Services
{
    public class DroneService : IDroneService
    {
        private readonly IDroneRepository _droneRepository;
        private readonly IModeloDroneRepository _modeloDroneRepository;


        public DroneService(IDroneRepository droneRepository, IModeloDroneRepository modeloDroneRepository)
        {
            _droneRepository = droneRepository;
            _modeloDroneRepository = modeloDroneRepository;
        }
        public async Task<DroneResponse> ObterPorIdAsync(Guid id)
        {
            var drone = await _droneRepository.ObterPorIdAsync(id);
            return drone.Adapt<DroneResponse>();
        }

        public async Task<IEnumerable<DroneResponse>> ObterTodosAsync()
        {
            var drones = await _droneRepository.ObterTodosAsync();
            return drones.Adapt<IEnumerable<DroneResponse>>();
        }

        public async Task<IEnumerable<DroneResponse>> ObterDronesDisponiveisAsync()
        {
            var drones = await _droneRepository.ObterDronesDisponiveisAsync();
            return drones.Adapt<IEnumerable<DroneResponse>>();
        }

        public async Task<ResultadoOperacaoResponse<DroneResponse>> AdicionarAsync(DroneRequest droneRequest)
        {
            var modelo = await _modeloDroneRepository.ObterPorIdAsync(droneRequest.ModeloId);
            if (modelo == null)
            {
                return new ResultadoOperacaoResponse<DroneResponse> { Sucesso = false, Mensagem = "Modelo de drone não encontrado." };
            }

            var drone = new Drone(modelo, droneRequest.NivelBateria);

            await _droneRepository.AdicionarAsync(drone);

            var droneResponse = drone.Adapt<DroneResponse>();
            return new ResultadoOperacaoResponse<DroneResponse> { Sucesso = true, Dados = droneResponse, Mensagem = "Drone adicionado à frota com sucesso!" };
        }
    }
}