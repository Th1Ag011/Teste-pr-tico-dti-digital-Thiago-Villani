using DroneDelivery.Application.Dtos.Response;
using DroneDelivery.Application.Dtos.Request;

namespace DroneDelivery.Application.Interfaces
{
    public interface IPedidoService
    {
        Task<ResultadoOperacaoResponse<PedidoResponse>> AdicionarAsync(PedidoRequest pedidoRequest);
        Task<PedidoResponse> ObterPorIdAsync(Guid id);
        Task<IEnumerable<PedidoResponse>> ObterTodosAsync();
    }
}
