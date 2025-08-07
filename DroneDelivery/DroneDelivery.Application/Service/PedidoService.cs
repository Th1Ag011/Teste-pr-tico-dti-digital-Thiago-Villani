using DroneDelivery.Application.Dtos.Response;
using DroneDelivery.Application.Interfaces;
using DroneDelivery.Domain.Entities;
using DroneDelivery.Domain.Interfaces;
using DroneDelivery.Application.Dtos.Request;
using Mapster;

namespace DroneDelivery.Application.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly IPedidoRepository _pedidoRepository;

        public PedidoService(IPedidoRepository pedidoRepository)
        {
            _pedidoRepository = pedidoRepository;
        }

        public async Task<ResultadoOperacaoResponse<PedidoResponse>> AdicionarAsync(PedidoRequest pedidoRequest)
        {
            try
            {
                const double UnidadeKm = 0.5;
                double localizacaoX = pedidoRequest.LocalizacaoColuna * UnidadeKm;
                double localizacaoY = pedidoRequest.LocalizacaoLinha * UnidadeKm;

                var pedido = new Pedido(localizacaoX, localizacaoY, pedidoRequest.PesoKg, pedidoRequest.Prioridade);

                await _pedidoRepository.AdicionarAsync(pedido);

                var pedidoResponse = pedido.Adapt<PedidoResponse>();
                return new ResultadoOperacaoResponse<PedidoResponse> { Sucesso = true, Dados = pedidoResponse, Mensagem = "Pedido criado com sucesso!" };
            }
            catch (ArgumentException ex)
            {
                return new ResultadoOperacaoResponse<PedidoResponse> { Sucesso = false, Mensagem = ex.Message };
            }
            catch (Exception)
            {
                return new ResultadoOperacaoResponse<PedidoResponse> { Sucesso = false, Mensagem = "Ocorreu um erro inesperado ao criar o pedido." };
            }
        }

        public async Task<PedidoResponse> ObterPorIdAsync(Guid id)
        {
            var pedido = await _pedidoRepository.ObterPorIdAsync(id);
            return pedido.Adapt<PedidoResponse>();
        }

        public async Task<IEnumerable<PedidoResponse>> ObterTodosAsync()
        {
            var pedidos = await _pedidoRepository.ObterPedidosPendentesOrdenadosAsync();
            return pedidos.Adapt<IEnumerable<PedidoResponse>>();
        }
    }
}

