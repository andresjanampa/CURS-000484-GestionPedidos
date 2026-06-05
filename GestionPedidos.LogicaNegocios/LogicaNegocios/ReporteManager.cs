using GestionPedidos.Datos.Context;
using GestionPedidos.Datos.Entidades;
using GestionPedidos.Datos.Enums;
using Microsoft.EntityFrameworkCore;

namespace GestionPedidos.LogicaNegocios
{
    public class ReporteManager
    {
        public async Task<List<Pedido>> ListarPedidosConfirmadosAsync()
        {
            using var db = new PedidosContext();

            return await db.Pedidos
                .Include(p => p.Cliente)
                .Where(p => p.EstadoPedido == EstadoPedido.Confirmado)
                .OrderByDescending(p => p.FechaCreacion)
                .ToListAsync();
        }

        public async Task<List<Producto>> ListarProductosBajoStockAsync(int stockMinimo = 5)
        {
            using var db = new PedidosContext();

            if (stockMinimo < 0)
                throw new ArgumentException("El stock minimo no puede ser negativo.");

            return await db.Productos
                .Where(p => p.Activo && p.Stock <= stockMinimo)
                .OrderBy(p => p.Stock)
                .ThenBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<List<(string Cliente, decimal TotalVendido)>> ListarTotalVendidoPorClienteAsync()
        {
            using var db = new PedidosContext();

            var resultado = await db.Pedidos
                .Include(p => p.Cliente)
                .Where(p => p.EstadoPedido == EstadoPedido.Confirmado)
                .GroupBy(p => new
                {
                    p.ClienteId,
                    p.Cliente.Nombre,
                    p.Cliente.Apellido
                })
                .Select(g => new
                {
                    Cliente = g.Key.Nombre + " " + g.Key.Apellido,
                    TotalVendido = g.Sum(p => p.Total)
                })
                .OrderByDescending(r => r.TotalVendido)
                .ToListAsync();

            return resultado
                .Select(r => (r.Cliente, r.TotalVendido))
                .ToList();
        }

        public async Task<List<(string Producto, int CantidadVendida)>> ListarProductosMasVendidosAsync()
        {
            using var db = new PedidosContext();

            var resultado = await db.DetallePedidos
                .Include(d => d.Producto)
                .Include(d => d.Pedido)
                .Where(d => d.Pedido.EstadoPedido == EstadoPedido.Confirmado)
                .GroupBy(d => new
                {
                    d.ProductoId,
                    d.Producto.Nombre
                })
                .Select(g => new
                {
                    Producto = g.Key.Nombre,
                    CantidadVendida = g.Sum(d => d.Cantidad)
                })
                .OrderByDescending(r => r.CantidadVendida)
                .ToListAsync();

            return resultado
                .Select(r => (r.Producto, r.CantidadVendida))
                .ToList();
        }
    }
}
