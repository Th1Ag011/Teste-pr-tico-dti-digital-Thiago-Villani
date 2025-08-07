using DroneDelivery.Application.Dtos.Response;
using DroneDelivery.Application.Interfaces;
using DroneDelivery.Domain.Interfaces;
using Mapster;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DroneDelivery.Application.Services
{
    public class ModeloDroneService : IModeloDroneService
    {
        private readonly IModeloDroneRepository _modeloDroneRepository;
        public ModeloDroneService(IModeloDroneRepository modeloDroneRepository) { _modeloDroneRepository = modeloDroneRepository; }
        public async Task<IEnumerable<ModeloDroneResponse>> ObterTodosAsync()
        {
            var modelos = await _modeloDroneRepository.ObterTodosAsync();
            return modelos.Adapt<IEnumerable<ModeloDroneResponse>>();
        }
    }
}