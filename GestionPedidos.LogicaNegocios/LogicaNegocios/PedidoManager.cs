using GestionPedidos.Datos.Context;
using GestionPedidos.Datos.Entidades;
using GestionPedidos.Datos.Enums;
using Microsoft.EntityFrameworkCore;

namespace GestionPedidos.LogicaNegocios
{
    public class PedidoManager
    {
        public async Task<int> CrearPedidoAsync(int clienteId)
        {
            using var db = new PedidosContext();

            if (clienteId <= 0)
                throw new ArgumentException("El id del cliente debe ser mayor que cero.");

            var cliente = await db.Clientes.FindAsync(clienteId);

            if (cliente == null)
                throw new InvalidOperationException("El cliente no existe.");

            if (!cliente.Activo)
                throw new InvalidOperationException("No se puede crear un pedido para un cliente desactivado.");

            var pedido = new Pedido
            {
                ClienteId = clienteId,
                FechaCreacion = DateTime.Now,
                EstadoPedido = EstadoPedido.Pendiente,
                Subtotal = 0,
                Descuento = 0,
                Total = 0
            };

            await db.Pedidos.AddAsync(pedido);
            await db.SaveChangesAsync();

            return pedido.PedidoId;
        }

        public async Task<int> AgregarProductoPedidoAsync(int pedidoId, int productoId, int cantidad)
        {
            using var db = new PedidosContext();

            if (pedidoId <= 0)
                throw new ArgumentException("El id del pedido debe ser mayor que cero.");

            if (productoId <= 0)
                throw new ArgumentException("El id del producto debe ser mayor que cero.");

            if (cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor que cero.");

            var pedido = await db.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Detalles)
                .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(p => p.PedidoId == pedidoId);

            if (pedido == null)
                throw new InvalidOperationException("El pedido no existe.");

            if (pedido.EstadoPedido != EstadoPedido.Pendiente)
                throw new InvalidOperationException("Solo se pueden agregar productos a pedidos pendientes.");

            var producto = await db.Productos.FindAsync(productoId);

            if (producto == null)
                throw new InvalidOperationException("El producto no existe.");

            if (!producto.Activo)
                throw new InvalidOperationException("No se puede agregar un producto desactivado.");

            var detalleActual = pedido.Detalles
                .FirstOrDefault(d => d.ProductoId == productoId);

            var cantidadTotal = cantidad + (detalleActual?.Cantidad ?? 0);

            if (producto.Stock < cantidadTotal)
                throw new InvalidOperationException("No hay stock suficiente para agregar el producto al pedido.");

            if (detalleActual == null)
            {
                var detalle = new DetallePedido
                {
                    PedidoId = pedidoId,
                    Pedido = pedido,
                    ProductoId = productoId,
                    Producto = producto,
                    Cantidad = cantidad,
                    PrecioUnitario = producto.Precio,
                    Subtotal = cantidad * producto.Precio
                };

                pedido.Detalles.Add(detalle);
            }
            else
            {
                detalleActual.Cantidad += cantidad;
                detalleActual.PrecioUnitario = producto.Precio;
                detalleActual.Subtotal = detalleActual.Cantidad * detalleActual.PrecioUnitario;
            }

            CalcularTotales(pedido);
            return await db.SaveChangesAsync();
        }

        public async Task<Pedido?> ObtenerPedidoConDetalleAsync(int pedidoId)
        {
            using var db = new PedidosContext();

            if (pedidoId <= 0)
                throw new ArgumentException("El id del pedido debe ser mayor que cero.");

            return await db.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Detalles)
                .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(p => p.PedidoId == pedidoId);
        }

        public async Task<int> ConfirmarPedidoAsync(int pedidoId)
        {
            using var db = new PedidosContext();

            if (pedidoId <= 0)
                throw new ArgumentException("El id del pedido debe ser mayor que cero.");

            var pedido = await db.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Detalles)
                .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(p => p.PedidoId == pedidoId);

            if (pedido == null)
                throw new InvalidOperationException("El pedido no existe.");

            if (pedido.EstadoPedido != EstadoPedido.Pendiente)
                throw new InvalidOperationException("Solo se pueden confirmar pedidos pendientes.");

            if (!pedido.Detalles.Any())
                throw new InvalidOperationException("No se puede confirmar un pedido sin productos.");

            foreach (var detalle in pedido.Detalles)
            {
                if (!detalle.Producto.Activo)
                    throw new InvalidOperationException($"El producto {detalle.Producto.Nombre} esta desactivado.");

                if (detalle.Producto.Stock < detalle.Cantidad)
                    throw new InvalidOperationException($"No hay stock suficiente para el producto {detalle.Producto.Nombre}.");
            }

            foreach (var detalle in pedido.Detalles)
            {
                detalle.PrecioUnitario = detalle.Producto.Precio;
                detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;
                detalle.Producto.Stock -= detalle.Cantidad;
            }

            CalcularTotales(pedido);
            pedido.EstadoPedido = EstadoPedido.Confirmado;

            return await db.SaveChangesAsync();
        }

        public async Task<int> CancelarPedidoAsync(int pedidoId)
        {
            using var db = new PedidosContext();

            if (pedidoId <= 0)
                throw new ArgumentException("El id del pedido debe ser mayor que cero.");

            var pedido = await db.Pedidos
                .Include(p => p.Detalles)
                .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(p => p.PedidoId == pedidoId);

            if (pedido == null)
                throw new InvalidOperationException("El pedido no existe.");

            if (pedido.EstadoPedido == EstadoPedido.Cancelado)
                throw new InvalidOperationException("El pedido ya se encuentra cancelado.");

            if (pedido.EstadoPedido == EstadoPedido.Confirmado)
            {
                foreach (var detalle in pedido.Detalles)
                {
                    detalle.Producto.Stock += detalle.Cantidad;
                }
            }

            pedido.EstadoPedido = EstadoPedido.Cancelado;
            return await db.SaveChangesAsync();
        }

        public async Task<List<Pedido>> ListarPedidosAsync()
        {
            using var db = new PedidosContext();

            return await db.Pedidos
                .Include(p => p.Cliente)
                .OrderByDescending(p => p.FechaCreacion)
                .ToListAsync();
        }

        public void CalcularTotales(Pedido pedido)
        {
            if (pedido == null)
                throw new ArgumentException("El pedido es obligatorio.");

            pedido.Subtotal = pedido.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario);
            pedido.Descuento = CalcularDescuento(pedido);
            pedido.Total = pedido.Subtotal - pedido.Descuento;
        }

        public decimal CalcularDescuento(Pedido pedido)
        {
            if (pedido == null)
                throw new ArgumentException("El pedido es obligatorio.");

            if (pedido.Cliente == null)
                return 0;

            if (pedido.Cliente.TipoCliente == TipoCliente.Corporativo && pedido.Subtotal >= 1000)
                return pedido.Subtotal * 0.15m;

            if (pedido.Cliente.TipoCliente == TipoCliente.Corporativo)
                return pedido.Subtotal * 0.10m;

            if (pedido.Subtotal >= 500)
                return pedido.Subtotal * 0.05m;

            return 0;
        }
    }
}
