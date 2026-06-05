using System.ComponentModel.DataAnnotations;

namespace GestionPedidos.Datos.Entidades
{
    public class Producto
    {
        [Key]
        public int ProductoId { get; set; }

        [Required]
        [MaxLength(80)]
        public string Nombre { get; set; } = string.Empty;

        public decimal Precio { get; set; }

        public int Stock { get; set; }

        public bool Activo { get; set; } = true;

        public List<DetallePedido> DetallesPedido { get; set; } = new();
    }
}
