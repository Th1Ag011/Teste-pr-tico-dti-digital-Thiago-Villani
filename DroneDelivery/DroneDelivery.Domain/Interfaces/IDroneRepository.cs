using DroneDelivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DroneDelivery.Domain.Interfaces
{
    public interface IDroneRepository
    {
        Task AdicionarAsync(Drone drone);
        Task AtualizarAsync(Drone drone);
        Task<Drone> ObterPorIdAsync(Guid id);
        Task<IEnumerable<Drone>> ObterTodosAsync();
        Task<IEnumerable<Drone>> ObterDronesDisponiveisAsync();
    }
}
