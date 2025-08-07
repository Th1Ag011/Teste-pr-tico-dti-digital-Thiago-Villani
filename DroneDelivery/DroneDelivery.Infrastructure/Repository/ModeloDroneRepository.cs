using DroneDelivery.Domain.Entities;
using DroneDelivery.Domain.Interfaces;
using DroneDelivery.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DroneDelivery.Infrastructure.Repositories
{
    public class ModeloDroneRepository : IModeloDroneRepository
    {
        private readonly DroneDeliveryDb _context;
        public ModeloDroneRepository(DroneDeliveryDb context) { _context = context; }
        public async Task<IEnumerable<ModeloDrone>> ObterTodosAsync() => await _context.ModelosDrone.ToListAsync();
        public async Task<ModeloDrone> ObterPorIdAsync(Guid id) => await _context.ModelosDrone.FindAsync(id);
    }
}