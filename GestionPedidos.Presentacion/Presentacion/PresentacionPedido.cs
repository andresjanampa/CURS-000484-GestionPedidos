using GestionPedidos.Datos.Entidades;
using GestionPedidos.LogicaNegocios;

namespace GestionPedidos.Presentacion.Presentacion
{
    public class PresentacionPedido
    {
        private readonly PedidoManager _manager = new();

        public async Task MostrarMenuAsync()
        {
            string opcion = string.Empty;

            while (opcion != "7")
            {
                Console.WriteLine("\n=========================================");
                Console.WriteLine("           GESTION DE PEDIDOS");
                Console.WriteLine("=========================================");
                Console.WriteLine("1. Crear pedido");
                Console.WriteLine("2. Agregar producto a pedido");
                Console.WriteLine("3. Ver detalle de pedido");
                Console.WriteLine("4. Confirmar pedido");
                Console.WriteLine("5. Cancelar pedido");
                Console.WriteLine("6. Listar pedidos");
                Console.WriteLine("7. Volver");
                Console.Write("\nSeleccione una opcion: ");

                opcion = Console.ReadLine() ?? string.Empty;

                try
                {
                    switch (opcion)
                    {
                        case "1":
                            await CrearPedidoAsync();
                            break;
                        case "2":
                            await AgregarProductoPedidoAsync();
                            break;
                        case "3":
                            await VerDetallePedidoAsync();
                            break;
                        case "4":
                            await ConfirmarPedidoAsync();
                            break;
                        case "5":
                            await CancelarPedidoAsync();
                            break;
                        case "6":
                            await ListarPedidosAsync();
                            break;
                        case "7":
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

        private async Task CrearPedidoAsync()
        {
            var clienteId = LeerEntero("Ingrese el id del cliente: ");
            var pedidoId = await _manager.CrearPedidoAsync(clienteId);
            Console.WriteLine($"Pedido creado correctamente. ID generado: {pedidoId}");
        }

        private async Task AgregarProductoPedidoAsync()
        {
            var pedidoId = LeerEntero("Ingrese el id del pedido: ");
            var productoId = LeerEntero("Ingrese el id del producto: ");
            var cantidad = LeerEntero("Ingrese la cantidad: ");

            var filas = await _manager.AgregarProductoPedidoAsync(pedidoId, productoId, cantidad);
            Console.WriteLine($"Producto agregado al pedido. Filas afectadas: {filas}");
        }

        private async Task VerDetallePedidoAsync()
        {
            var pedidoId = LeerEntero("Ingrese el id del pedido: ");
            var pedido = await _manager.ObtenerPedidoConDetalleAsync(pedidoId);

            if (pedido == null)
            {
                Console.WriteLine("El pedido no existe.");
                return;
            }

            MostrarPedidoConDetalle(pedido);
        }

        private async Task ConfirmarPedidoAsync()
        {
            var pedidoId = LeerEntero("Ingrese el id del pedido: ");
            var filas = await _manager.ConfirmarPedidoAsync(pedidoId);
            Console.WriteLine($"Pedido confirmado correctamente. Filas afectadas: {filas}");
        }

        private async Task CancelarPedidoAsync()
        {
            var pedidoId = LeerEntero("Ingrese el id del pedido: ");
            var filas = await _manager.CancelarPedidoAsync(pedidoId);
            Console.WriteLine($"Pedido cancelado correctamente. Filas afectadas: {filas}");
        }

        private async Task ListarPedidosAsync()
        {
            var pedidos = await _manager.ListarPedidosAsync();

            if (!pedidos.Any())
            {
                Console.WriteLine("No hay pedidos registrados.");
                return;
            }

            foreach (var pedido in pedidos)
            {
                Console.WriteLine($"ID: {pedido.PedidoId} | Cliente: {pedido.Cliente.Nombre} {pedido.Cliente.Apellido} | Fecha: {pedido.FechaCreacion:yyyy-MM-dd HH:mm} | Estado: {pedido.EstadoPedido} | Total: {pedido.Total:C}");
            }
        }

        private static void MostrarPedidoConDetalle(Pedido pedido)
        {
            Console.WriteLine("\n=========================================");
            Console.WriteLine($"Pedido ID: {pedido.PedidoId}");
            Console.WriteLine($"Cliente: {pedido.Cliente.Nombre} {pedido.Cliente.Apellido}");
            Console.WriteLine($"Fecha: {pedido.FechaCreacion:yyyy-MM-dd HH:mm}");
            Console.WriteLine($"Estado: {pedido.EstadoPedido}");
            Console.WriteLine("-----------------------------------------");

            if (!pedido.Detalles.Any())
            {
                Console.WriteLine("El pedido no tiene productos.");
            }
            else
            {
                foreach (var detalle in pedido.Detalles)
                {
                    Console.WriteLine($"Producto: {detalle.Producto.Nombre} | Cantidad: {detalle.Cantidad} | Precio: {detalle.PrecioUnitario:C} | Subtotal: {detalle.Subtotal:C}");
                }
            }

            Console.WriteLine("-----------------------------------------");
            Console.WriteLine($"Subtotal: {pedido.Subtotal:C}");
            Console.WriteLine($"Descuento: {pedido.Descuento:C}");
            Console.WriteLine($"Total: {pedido.Total:C}");
        }

        private static int LeerEntero(string mensaje)
        {
            Console.Write(mensaje);
            var valor = Console.ReadLine();

            if (!int.TryParse(valor, out var numero) || numero <= 0)
                throw new ArgumentException("Debe ingresar un numero entero mayor que cero.");

            return numero;
        }
    }
}
