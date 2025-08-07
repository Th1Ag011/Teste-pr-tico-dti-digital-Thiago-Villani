using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneDelivery.Application.Dtos.Response
{
    public class VooResponse
    {
        public Guid Id { get; set; }
        public Guid DroneId { get; set; }
        public IEnumerable<PedidoResponse> Pedidos { get; set; }
        public string StatusVoo { get; set; }
    }
}
