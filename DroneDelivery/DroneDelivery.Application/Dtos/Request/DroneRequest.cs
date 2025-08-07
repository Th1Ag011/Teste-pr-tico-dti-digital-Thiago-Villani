using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneDelivery.Application.Dtos.Request
{
    public class DroneRequest
    {
        [Required(ErrorMessage = "É obrigatório selecionar um modelo.")]
        public Guid ModeloId { get; set; }

        [Required]
        [Range(0, 100, ErrorMessage = "O nível da bateria deve estar entre 0 e 100.")]
        public int NivelBateria { get; set; }
    }
}
