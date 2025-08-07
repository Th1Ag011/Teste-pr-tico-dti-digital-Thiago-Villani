using DroneDelivery.Domain.Entities;
using DroneDelivery.Domain.Interfaces;
using DroneDelivery.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DroneDelivery.Infrastructure.Repositories
{
    public class VooRepository : IVooRepository
    {
        private readonly DroneDeliveryDb _context;

        public VooRepository(DroneDeliveryDb context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Voo voo)
        {
            await _context.Voos.AddAsync(voo);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Voo voo)
        {
            _context.Voos.Update(voo);
            await _context.SaveChangesAsync();
        }

        public async Task<Voo> ObterPorIdComPedidosAsync(Guid id)
        {
            return await _context.Voos
                .Include(v => v.Pedidos)
                .FirstOrDefaultAsync(v => v.Id == id);
        }
    }
}
