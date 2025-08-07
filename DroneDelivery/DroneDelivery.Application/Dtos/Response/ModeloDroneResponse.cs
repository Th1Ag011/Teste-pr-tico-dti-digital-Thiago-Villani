using System;

namespace DroneDelivery.Application.Dtos.Response
{
    public class ModeloDroneResponse
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public double CapacidadeMaxKg { get; set; }
    }
}