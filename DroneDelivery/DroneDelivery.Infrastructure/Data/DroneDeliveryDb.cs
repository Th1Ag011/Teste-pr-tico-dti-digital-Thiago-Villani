using DroneDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DroneDelivery.Infrastructure.Data
{
    public class DroneDeliveryDb : DbContext
    {
        public DroneDeliveryDb(DbContextOptions<DroneDeliveryDb> options) : base(options) { }

        public DbSet<Drone> Drones { get; set; }
        public DbSet<ModeloDrone> ModelosDrone { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<Voo> Voos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Pedido>(entity =>
            {
                entity.Property(p => p.NumeroPedido)
                      .ValueGeneratedOnAdd()
                      .UseIdentityColumn();
            });


            modelBuilder.Entity<Voo>()
                .Navigation(v => v.Pedidos)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
