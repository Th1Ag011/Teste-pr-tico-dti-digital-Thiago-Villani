using DroneDelivery.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace DroneDelivery.Domain.Interfaces
{
    public interface IModeloDroneRepository
    {
        Task<IEnumerable<ModeloDrone>> ObterTodosAsync();
        Task<ModeloDrone> ObterPorIdAsync(Guid id);
    }
}