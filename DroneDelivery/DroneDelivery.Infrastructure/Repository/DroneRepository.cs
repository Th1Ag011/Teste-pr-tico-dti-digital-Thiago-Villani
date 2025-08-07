using DroneDelivery.Domain.Entities;
using DroneDelivery.Domain.Enums;
using DroneDelivery.Domain.Interfaces;
using DroneDelivery.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DroneDelivery.Infrastructure.Repositories
{
    public class DroneRepository : IDroneRepository
    {
        private readonly DroneDeliveryDb _context;

        public DroneRepository(DroneDeliveryDb context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Drone drone)
        {
            await _context.Drones.AddAsync(drone);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Drone drone)
        {
            _context.Drones.Update(drone);
            await _context.SaveChangesAsync();
        }

        public async Task<Drone> ObterPorIdAsync(Guid id)
        {
            return await _context.Drones
                .Include(d => d.ModeloDrone)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<IEnumerable<Drone>> ObterTodosAsync()
        {
            return await _context.Drones
                .Include(d => d.ModeloDrone)
                .ToListAsync();
        }

        public async Task<IEnumerable<Drone>> ObterDronesDisponiveisAsync()
        {
            return await _context.Drones
                .Include(d => d.ModeloDrone)
                .Where(d => d.Status == DroneStatus.Parado)
                .ToListAsync();
        }
    }
}
