using GestionPedidos.Datos.Enums;
using System.ComponentModel.DataAnnotations;

namespace GestionPedidos.Datos.Entidades
{
    public class Pedido
    {
        [Key]
        public int PedidoId { get; set; }

        public int ClienteId { get; set; }

        public Cliente Cliente { get; set; } = null!;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public EstadoPedido EstadoPedido { get; set; } = EstadoPedido.Pendiente;

        public decimal Subtotal { get; set; }

        public decimal Descuento { get; set; }

        public decimal Total { get; set; }

        public List<DetallePedido> Detalles { get; set; } = new();
    }
}
