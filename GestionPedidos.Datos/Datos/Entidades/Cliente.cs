using GestionPedidos.Datos.Enums;
using System.ComponentModel.DataAnnotations;

namespace GestionPedidos.Datos.Entidades
{
    public class Cliente
    {
        [Key]
        public int ClienteId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Apellido { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        public TipoCliente TipoCliente { get; set; }

        public bool Activo { get; set; } = true;

        public List<Pedido> Pedidos { get; set; } = new();
    }
}
