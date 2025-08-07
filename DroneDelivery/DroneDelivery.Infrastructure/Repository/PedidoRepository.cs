using DroneDelivery.Domain.Entities;
using DroneDelivery.Domain.Enums;
using DroneDelivery.Domain.Interfaces;
using DroneDelivery.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DroneDelivery.Infrastructure.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly DroneDeliveryDb _context;

        public PedidoRepository(DroneDeliveryDb context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Pedido pedido)
        {   
          await _context.Pedidos.AddAsync(pedido);
          await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Pedido pedido)
        {
            _context.Pedidos.Update(pedido);
            await _context.SaveChangesAsync();
        }

        public async Task<Pedido> ObterPorIdAsync(Guid id)
        {
            return await _context.Pedidos.FindAsync(id);
        }

        public async Task<IEnumerable<Pedido>> ObterPedidosPendentesOrdenadosAsync()
        {
            return await _context.Pedidos
                .Where(p => p.Status == PedidoStatus.Pendente)
                .OrderByDescending(p => p.Prioridade)
                .ToListAsync();
        }
    }
}
