using GestionPedidos.LogicaNegocios;

namespace GestionPedidos.Presentacion.Presentacion
{
    public class PresentacionProducto
    {
        private readonly ProductoManager _manager = new();

        public async Task MostrarMenuAsync()
        {
            string opcion = string.Empty;

            while (opcion != "5")
            {
                Console.WriteLine("\n=========================================");
                Console.WriteLine("          GESTION DE PRODUCTOS");
                Console.WriteLine("=========================================");
                Console.WriteLine("1. Registrar producto");
                Console.WriteLine("2. Listar productos");
                Console.WriteLine("3. Actualizar producto");
                Console.WriteLine("4. Desactivar producto");
                Console.WriteLine("5. Volver");
                Console.Write("\nSeleccione una opcion: ");

                opcion = Console.ReadLine() ?? string.Empty;

                try
                {
                    switch (opcion)
                    {
                        case "1":
                            await RegistrarProductoAsync();
                            break;
                        case "2":
                            await ListarProductosAsync();
                            break;
                        case "3":
                            await ActualizarProductoAsync();
                            break;
                        case "4":
                            await DesactivarProductoAsync();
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

        private async Task RegistrarProductoAsync()
        {
            var nombre = LeerTexto("Nombre: ");
            var precio = LeerDecimal("Precio: ");
            var stock = LeerEnteroCeroPermitido("Stock: ");

            var filas = await _manager.RegistrarProductoAsync(nombre, precio, stock);
            Console.WriteLine($"Producto registrado correctamente. Filas afectadas: {filas}");
        }

        private async Task ListarProductosAsync()
        {
            var productos = await _manager.ListarProductosAsync();

            if (!productos.Any())
            {
                Console.WriteLine("No hay productos registrados.");
                return;
            }

            foreach (var producto in productos)
            {
                var estado = producto.Activo ? "Activo" : "Inactivo";
                Console.WriteLine($"ID: {producto.ProductoId} | {producto.Nombre} | Precio: {producto.Precio:C} | Stock: {producto.Stock} | Estado: {estado}");
            }
        }

        private async Task ActualizarProductoAsync()
        {
            var productoId = LeerEntero("Ingrese el id del producto: ");
            var nombre = LeerTexto("Nuevo nombre: ");
            var precio = LeerDecimal("Nuevo precio: ");
            var stock = LeerEnteroCeroPermitido("Nuevo stock: ");

            var filas = await _manager.ActualizarProductoAsync(productoId, nombre, precio, stock);
            Console.WriteLine($"Producto actualizado correctamente. Filas afectadas: {filas}");
        }

        private async Task DesactivarProductoAsync()
        {
            var productoId = LeerEntero("Ingrese el id del producto: ");
            var filas = await _manager.DesactivarProductoAsync(productoId);
            Console.WriteLine($"Producto desactivado correctamente. Filas afectadas: {filas}");
        }

        private static string LeerTexto(string mensaje)
        {
            Console.Write(mensaje);
            var valor = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException("El valor ingresado no puede estar vacio.");

            return valor.Trim();
        }

        private static int LeerEntero(string mensaje)
        {
            Console.Write(mensaje);
            var valor = Console.ReadLine();

            if (!int.TryParse(valor, out var numero) || numero <= 0)
                throw new ArgumentException("Debe ingresar un numero entero mayor que cero.");

            return numero;
        }

        private static int LeerEnteroCeroPermitido(string mensaje)
        {
            Console.Write(mensaje);
            var valor = Console.ReadLine();

            if (!int.TryParse(valor, out var numero) || numero < 0)
                throw new ArgumentException("Debe ingresar un numero entero mayor o igual a cero.");

            return numero;
        }

        private static decimal LeerDecimal(string mensaje)
        {
            Console.Write(mensaje);
            var valor = Console.ReadLine();

            if (!decimal.TryParse(valor, out var numero) || numero <= 0)
                throw new ArgumentException("Debe ingresar un numero decimal mayor que cero.");

            return numero;
        }
    }
}
