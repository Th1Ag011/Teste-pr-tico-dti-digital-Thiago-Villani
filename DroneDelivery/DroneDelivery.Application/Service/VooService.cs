using DroneDelivery.Application.Dtos.Response;
using DroneDelivery.Application.Interfaces;
using DroneDelivery.Domain.Entities;
using DroneDelivery.Domain.Interfaces;
using Mapster;


namespace DroneDelivery.Application.Services
{
    public class VooService : IVooService
    {
        private readonly IVooRepository _vooRepository;
        private readonly IDroneRepository _droneRepository;
        private readonly IPedidoRepository _pedidoRepository;

        public VooService(IVooRepository vooRepository, IDroneRepository droneRepository, IPedidoRepository pedidoRepository)
        {
            _vooRepository = vooRepository;
            _droneRepository = droneRepository;
            _pedidoRepository = pedidoRepository;
        }

        public async Task<ResultadoOperacaoResponse<IEnumerable<VooResponse>>> AlocarPedidosEmVooAsync()
        {
            var dronesDisponiveis = (await _droneRepository.ObterDronesDisponiveisAsync()).ToList();
            var pedidosPendentes = (await _pedidoRepository.ObterPedidosPendentesOrdenadosAsync()).ToList();

            if (!dronesDisponiveis.Any())
                return new ResultadoOperacaoResponse<IEnumerable<VooResponse>> { Sucesso = false, Mensagem = "Nenhum drone disponível para alocação." };

            if (!pedidosPendentes.Any())
                return new ResultadoOperacaoResponse<IEnumerable<VooResponse>> { Sucesso = false, Mensagem = "Nenhum pedido pendente para alocação." };

            var voosCriados = new List<Voo>();

            foreach (var drone in dronesDisponiveis)
            {
                double cargaAtualKg = 0;
                var voo = new Voo(drone.Id);

                foreach (var pedido in pedidosPendentes.ToList())
                {
                    if (cargaAtualKg + pedido.PesoKg <= drone.ModeloDrone.CapacidadeMaxKg)
                    {
                        voo.AdicionarPedido(pedido);
                        cargaAtualKg += pedido.PesoKg;
                        pedidosPendentes.Remove(pedido);
                    }
                }

                if (voo.Pedidos.Any())
                {
                    drone.IniciarTransporte();
                    voo.Pedidos.ToList().ForEach(p => p.MarcarEmTransporte());

                    voosCriados.Add(voo);

                    await _droneRepository.AtualizarAsync(drone);
                    await _vooRepository.AdicionarAsync(voo);
                    foreach (var p in voo.Pedidos) { await _pedidoRepository.AtualizarAsync(p); }
                }
            }

            if (!voosCriados.Any())
                return new ResultadoOperacaoResponse<IEnumerable<VooResponse>> { Sucesso = false, Mensagem = "Não foi possível alocar nenhum pedido nos drones disponíveis (verifique a capacidade)." };

            var voosResponse = voosCriados.Adapt<IEnumerable<VooResponse>>();
            return new ResultadoOperacaoResponse<IEnumerable<VooResponse>> { Sucesso = true, Dados = voosResponse, Mensagem = $"{voosCriados.Count} voo(s) criado(s) com sucesso!" };
        }
    }
}
