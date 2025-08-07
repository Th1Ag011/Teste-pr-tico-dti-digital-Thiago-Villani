using DroneDelivery.Domain.Enums;
using System;

namespace DroneDelivery.Domain.Entities
{
    public class Pedido
    {
        public Guid Id { get; private set; }
        public int NumeroPedido { get; private set; }
        public Guid? VooId { get; private set; }
        public double PesoKg { get; private set; }
        public Prioridade Prioridade { get; private set; }
        public PedidoStatus Status { get; private set; }
        public DateTime? DataEntrega { get; private set; }
        public double LocalizacaoX { get; private set; }
        public double LocalizacaoY { get; private set; }

        private Pedido() { }
        public Pedido(double localizacaoX, double localizacaoY, double pesoKg, Prioridade prioridade)
        {
            if (pesoKg <= 0) throw new ArgumentException("Peso deve ser maior que zero.", nameof(pesoKg));

            Id = Guid.NewGuid();
            VooId = null;
            PesoKg = pesoKg;
            Prioridade = prioridade;
            Status = PedidoStatus.Pendente;

            LocalizacaoX = localizacaoX;
            LocalizacaoY = localizacaoY;
        }

        public void AtribuirVoo(Guid vooId)
        {
            if (vooId == Guid.Empty)
                throw new ArgumentException("ID do voo inválido.", nameof(vooId));
            if (Status != PedidoStatus.Pendente)
                throw new InvalidOperationException("Só é possível atribuir um voo a um pedido pendente.");

            VooId = vooId;
        }

        public void MarcarEmTransporte()
        {
            if (Status != PedidoStatus.Pendente)
                throw new InvalidOperationException("Só é possível marcar como em transporte se estiver pendente.");
            Status = PedidoStatus.EmTransporte;
        }

        public void MarcarEntregue()
        {
            if (Status != PedidoStatus.EmTransporte)
                throw new InvalidOperationException("Só é possível marcar como entregue se estiver em transporte.");
            Status = PedidoStatus.Entregue;
            DataEntrega = DateTime.UtcNow;
        }

        public void Cancelar()
        {
            if (Status == PedidoStatus.Entregue)
                throw new InvalidOperationException("Não é possível cancelar pedido já entregue.");
            Status = PedidoStatus.Cancelado;
        }
    }
}
