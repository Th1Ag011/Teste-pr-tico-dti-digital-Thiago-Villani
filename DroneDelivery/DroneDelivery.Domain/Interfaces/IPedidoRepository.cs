using DroneDelivery.Domain.Entities;

namespace DroneDelivery.Domain.Interfaces
{
    public interface IPedidoRepository
    {
        Task AdicionarAsync(Pedido pedido);
        Task AtualizarAsync(Pedido pedido);
        Task<Pedido> ObterPorIdAsync(Guid id);
        Task<IEnumerable<Pedido>> ObterPedidosPendentesOrdenadosAsync();
    }
}
