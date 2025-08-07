using DroneDelivery.Application.Dtos.Request;
using DroneDelivery.Application.Dtos.Response;

namespace DroneDelivery.Application.Interfaces
{
    public interface IDroneService
    {
        Task<DroneResponse> ObterPorIdAsync(Guid id);
        Task<IEnumerable<DroneResponse>> ObterTodosAsync();
        Task<IEnumerable<DroneResponse>> ObterDronesDisponiveisAsync();
        Task<ResultadoOperacaoResponse<DroneResponse>> AdicionarAsync(DroneRequest droneRequest);
    }
}
