using GestionPedidos.LogicaNegocios;

namespace GestionPedidos.Presentacion.Presentacion
{
    public class PresentacionReporte
    {
        private readonly ReporteManager _manager = new();

        public async Task MostrarMenuAsync()
        {
            string opcion = string.Empty;

            while (opcion != "5")
            {
                Console.WriteLine("\n=========================================");
                Console.WriteLine("              REPORTES");
                Console.WriteLine("=========================================");
                Console.WriteLine("1. Pedidos confirmados");
                Console.WriteLine("2. Productos con bajo stock");
                Console.WriteLine("3. Total vendido por cliente");
                Console.WriteLine("4. Productos mas vendidos");
                Console.WriteLine("5. Volver");
                Console.Write("\nSeleccione una opcion: ");

                opcion = Console.ReadLine() ?? string.Empty;

                try
                {
                    switch (opcion)
                    {
                        case "1":
                            await ListarPedidosConfirmadosAsync();
                            break;
                        case "2":
                            await ListarProductosBajoStockAsync();
                            break;
                        case "3":
                            await ListarTotalVendidoPorClienteAsync();
                            break;
                        case "4":
                            await ListarProductosMasVendidosAsync();
                            break;
                        case "5":
                            break;
                        default:
                            Console.WriteLine("Opcion no valida.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        private async Task ListarPedidosConfirmadosAsync()
        {
            var pedidos = await _manager.ListarPedidosConfirmadosAsync();

            if (!pedidos.Any())
            {
                Console.WriteLine("No hay pedidos confirmados.");
                return;
            }

            foreach (var pedido in pedidos)
            {
                Console.WriteLine($"Pedido: {pedido.PedidoId} | Cliente: {pedido.Cliente.Nombre} {pedido.Cliente.Apellido} | Fecha: {pedido.FechaCreacion:yyyy-MM-dd HH:mm} | Total: {pedido.Total:C}");
            }
        }

        private async Task ListarProductosBajoStockAsync()
        {
            var productos = await _manager.ListarProductosBajoStockAsync();

            if (!productos.Any())
            {
                Console.WriteLine("No hay productos con bajo stock.");
                return;
            }

            foreach (var producto in productos)
            {
                Console.WriteLine($"Producto: {producto.Nombre} | Stock: {producto.Stock} | Precio: {producto.Precio:C}");
            }
        }

        private async Task ListarTotalVendidoPorClienteAsync()
        {
            var reporte = await _manager.ListarTotalVendidoPorClienteAsync();

            if (!reporte.Any())
            {
                Console.WriteLine("No hay ventas confirmadas por cliente.");
                return;
            }

            foreach (var item in reporte)
            {
                Console.WriteLine($"Cliente: {item.Cliente} | Total vendido: {item.TotalVendido:C}");
            }
        }

        private async Task ListarProductosMasVendidosAsync()
        {
            var reporte = await _manager.ListarProductosMasVendidosAsync();

            if (!reporte.Any())
            {
                Console.WriteLine("No hay productos vendidos.");
                return;
            }

            foreach (var item in reporte)
            {
                Console.WriteLine($"Producto: {item.Producto} | Cantidad vendida: {item.CantidadVendida}");
            }
        }
    }
}
