namespace DroneDelivery.Domain.Entities
{
    public class Voo
    {
        public Guid Id { get; private set; }
        public Guid DroneId { get; private set; }

        public List<Pedido> Pedidos { get; private set; }

        public Voo() { }
        public Voo(Guid droneId)
        {
            Id = Guid.NewGuid();
            DroneId = droneId;
            Pedidos = new List<Pedido>();
        }

        public void AdicionarPedido(Pedido pedido)
        {
            if (pedido == null) throw new ArgumentNullException(nameof(pedido));
            Pedidos.Add(pedido);
        }

        public void Iniciar()
        {
            if (!Pedidos.Any())
                throw new InvalidOperationException("Não há pedidos alocados para este voo.");
        }
    }
}
