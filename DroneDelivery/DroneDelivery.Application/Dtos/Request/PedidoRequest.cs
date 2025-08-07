using DroneDelivery.Domain.Enums;
using System.ComponentModel.DataAnnotations;


namespace DroneDelivery.Application.Dtos.Request
{
    public class PedidoRequest
    {
        [Required]
        [Range(0.1, 1000, ErrorMessage = "O peso deve ser maior que zero.")]
        public double PesoKg { get; set; }
        [Required]
        public Prioridade Prioridade { get; set; }
        [Required]
        public int LocalizacaoColuna { get; set; }
        [Required]
        public int LocalizacaoLinha { get; set; }
    }
}
