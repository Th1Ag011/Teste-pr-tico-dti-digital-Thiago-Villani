using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneDelivery.Application.Dtos.Response
{
    public class DroneResponse
    {
        public Guid Id { get; set; }
        public string Status { get; set; }
        public int NivelBateria { get; set; }
        public string ModeloNome { get; set; }
        public double CapacidadeMaxKg { get; set; }
        public double CargaAtualKg { get; set; }
        public IEnumerable<PedidoResponse> Pedidos { get; set; }
    }
}
