using DroneDelivery.Domain.Entities;
using System;

namespace DroneDelivery.Domain.Interfaces
{
    public interface IVooRepository
    {
        Task AdicionarAsync(Voo voo);
        Task AtualizarAsync(Voo voo);
        Task<Voo> ObterPorIdComPedidosAsync(Guid id);
    }
}
