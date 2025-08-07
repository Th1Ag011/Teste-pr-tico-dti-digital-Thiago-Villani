

namespace DroneDelivery.Application.Dtos.Response
{
    public class PedidoResponse
    {
        public Guid Id { get; set; }
        public int NumeroPedido { get; set; }
        public double PesoKg { get; set; }
        public string Status { get; set; }
        public string Prioridade { get; set; }
        public DateTime? DataEntrega { get; set; }
        public double LocalizacaoX { get; set; }
        public double LocalizacaoY { get; set; }
    }
}
