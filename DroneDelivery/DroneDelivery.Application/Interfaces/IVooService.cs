using DroneDelivery.Application.Dtos.Response;

namespace DroneDelivery.Application.Interfaces
{
    public interface IVooService
    {
        Task<ResultadoOperacaoResponse<IEnumerable<VooResponse>>> AlocarPedidosEmVooAsync();
    }
}
