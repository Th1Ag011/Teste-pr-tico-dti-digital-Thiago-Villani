using DroneDelivery.Domain.Enums;

namespace DroneDelivery.Domain.Entities
{
    public class Drone
    {
        public Guid Id { get; private set; }
        public Guid ModeloId { get; private set; }
        public DroneStatus Status { get; private set; }
        public ModeloDrone ModeloDrone { get; private set; }
        public int NivelBateria { get; private set; }

        private Drone() { }

        public Drone(ModeloDrone modeloDrone, int nivelBateriaInicial)
        {
            if (modeloDrone == null) throw new ArgumentNullException(nameof(modeloDrone));
            if (nivelBateriaInicial < 0 || nivelBateriaInicial > 100)
                throw new ArgumentException("Nível de bateria deve estar entre 0 e 100.", nameof(nivelBateriaInicial));

            Id = Guid.NewGuid();
            ModeloId = modeloDrone.Id;
            ModeloDrone = modeloDrone;
            NivelBateria = nivelBateriaInicial;
            Status = DroneStatus.Parado;
        }

        public void IniciarTransporte()
        {
            if (Status != DroneStatus.Parado)
                throw new InvalidOperationException("Drone não está disponível.");

            Status = DroneStatus.EmVoo;
        }

        public void CompletarTransporte()
        {
            if (Status != DroneStatus.EmVoo)
                throw new InvalidOperationException("Drone não está em transporte.");

            Status = DroneStatus.Parado;
        }

        public void RecarregarBateria(int percentual)
        {
            if (percentual <= 0) throw new ArgumentException("Percentual deve ser positivo.", nameof(percentual));
            NivelBateria = Math.Min(100, NivelBateria + percentual);
        }
    }
}