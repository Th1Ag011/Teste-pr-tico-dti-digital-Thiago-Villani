using DroneDelivery.Application.Dtos.Response;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DroneDelivery.Application.Interfaces
{
    public interface IModeloDroneService
    {
        Task<IEnumerable<ModeloDroneResponse>> ObterTodosAsync();
    }
}