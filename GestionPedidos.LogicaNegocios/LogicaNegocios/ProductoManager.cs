using GestionPedidos.Datos.Context;
using GestionPedidos.Datos.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GestionPedidos.LogicaNegocios
{
    public class ProductoManager
    {
        public async Task<int> RegistrarProductoAsync(string nombre, decimal precio, int stock)
        {
            using var db = new PedidosContext();
            ValidarDatosProducto(nombre, precio, stock);
            var nombreLimpio = nombre.Trim();

            var productoExiste = await db.Productos
                .AnyAsync(p => p.Nombre == nombreLimpio);

            if (productoExiste)
                throw new InvalidOperationException("Ya existe un producto registrado con ese nombre.");

            var producto = new Producto
            {
                Nombre = nombreLimpio,
                Precio = precio,
                Stock = stock,
                Activo = true
            };

            await db.Productos.AddAsync(producto);
            return await db.SaveChangesAsync();
        }

        public async Task<List<Producto>> ListarProductosAsync()
        {
            using var db = new PedidosContext();

            return await db.Productos
                .OrderBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<Producto?> BuscarProductoPorIdAsync(int productoId)
        {
            using var db = new PedidosContext();

            if (productoId <= 0)
                throw new ArgumentException("El id del producto debe ser mayor que cero.");

            return await db.Productos
                .FirstOrDefaultAsync(p => p.ProductoId == productoId);
        }

        public async Task<int> ActualizarProductoAsync(int productoId, string nombre, decimal precio, int stock)
        {
            using var db = new PedidosContext();

            if (productoId <= 0)
                throw new ArgumentException("El id del producto debe ser mayor que cero.");

            ValidarDatosProducto(nombre, precio, stock);
            var nombreLimpio = nombre.Trim();

            var producto = await db.Productos.FindAsync(productoId);

            if (producto == null)
                throw new InvalidOperationException("El producto no existe.");

            var productoExiste = await db.Productos
                .AnyAsync(p => p.Nombre == nombreLimpio && p.ProductoId != productoId);

            if (productoExiste)
                throw new InvalidOperationException("Ya existe otro producto registrado con ese nombre.");

            producto.Nombre = nombreLimpio;
            producto.Precio = precio;
            producto.Stock = stock;

            return await db.SaveChangesAsync();
        }

        public async Task<int> DesactivarProductoAsync(int productoId)
        {
            using var db = new PedidosContext();

            if (productoId <= 0)
                throw new ArgumentException("El id del producto debe ser mayor que cero.");

            var producto = await db.Productos.FindAsync(productoId);

            if (producto == null)
                throw new InvalidOperationException("El producto no existe.");

            if (!producto.Activo)
                throw new InvalidOperationException("El producto ya se encuentra desactivado.");

            producto.Activo = false;
            return await db.SaveChangesAsync();
        }

        public async Task<bool> ValidarStockDisponibleAsync(int productoId, int cantidad)
        {
            using var db = new PedidosContext();

            if (productoId <= 0)
                throw new ArgumentException("El id del producto debe ser mayor que cero.");

            if (cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor que cero.");

            var producto = await db.Productos.FindAsync(productoId);

            if (producto == null)
                throw new InvalidOperationException("El producto no existe.");

            if (!producto.Activo)
                throw new InvalidOperationException("El producto se encuentra desactivado.");

            return producto.Stock >= cantidad;
        }

        private static void ValidarDatosProducto(string nombre, decimal precio, int stock)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del producto es obligatorio.");

            if (precio <= 0)
                throw new ArgumentException("El precio del producto debe ser mayor que cero.");

            if (stock < 0)
                throw new ArgumentException("El stock del producto no puede ser negativo.");
        }
    }
}
