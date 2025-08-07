using System;

namespace DroneDelivery.Domain.Entities
{
    public class ModeloDrone
    {
        public Guid Id { get; private set; }
        public string Nome { get; private set; }
        public double CapacidadeMaxKg { get; private set; }
        public double AlcanceMaxKm { get; private set; }
        public double VelocidadeMediaKmh { get; private set; }
        public double AutonomiaKm { get; private set; }

        public ModeloDrone() { }

        public ModeloDrone(string nome, double capacidadeMaxKg, double alcanceMaxKm, double velocidadeMediaKmh, double autonomiaKm)
        {
            if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome inválido.", nameof(nome));
            if (capacidadeMaxKg <= 0) throw new ArgumentException("Capacidade deve ser maior que zero.", nameof(capacidadeMaxKg));
            if (alcanceMaxKm <= 0) throw new ArgumentException("Alcance deve ser maior que zero.", nameof(alcanceMaxKm));
            if (velocidadeMediaKmh <= 0) throw new ArgumentException("Velocidade deve ser maior que zero.", nameof(velocidadeMediaKmh));
            if (autonomiaKm <= 0) throw new ArgumentException("Autonomia deve ser maior que zero.", nameof(autonomiaKm));

            Id = Guid.NewGuid();
            Nome = nome;
            CapacidadeMaxKg = capacidadeMaxKg;
            AlcanceMaxKm = alcanceMaxKm;
            VelocidadeMediaKmh = velocidadeMediaKmh;
            AutonomiaKm = autonomiaKm;
        }
    }
}
