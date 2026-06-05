using GestionPedidos.Datos.Enums;
using GestionPedidos.LogicaNegocios;

namespace GestionPedidos.Presentacion.Presentacion
{
    public class PresentacionCliente
    {
        private readonly ClienteManager _manager = new();

        public async Task MostrarMenuAsync()
        {
            string opcion = string.Empty;

            while (opcion != "5")
            {
                Console.WriteLine("\n=========================================");
                Console.WriteLine("          GESTION DE CLIENTES");
                Console.WriteLine("=========================================");
                Console.WriteLine("1. Registrar cliente");
                Console.WriteLine("2. Listar clientes");
                Console.WriteLine("3. Actualizar cliente");
                Console.WriteLine("4. Desactivar cliente");
                Console.WriteLine("5. Volver");
                Console.Write("\nSeleccione una opcion: ");

                opcion = Console.ReadLine() ?? string.Empty;

                try
                {
                    switch (opcion)
                    {
                        case "1":
                            await RegistrarClienteAsync();
                            break;
                        case "2":
                            await ListarClientesAsync();
                            break;
                        case "3":
                            await ActualizarClienteAsync();
                            break;
                        case "4":
                            await DesactivarClienteAsync();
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

        private async Task RegistrarClienteAsync()
        {
            var nombre = LeerTexto("Nombre: ");
            var apellido = LeerTexto("Apellido: ");
            var email = LeerTexto("Email: ");
            var tipoCliente = LeerTipoCliente();

            var filas = await _manager.RegistrarClienteAsync(nombre, apellido, email, tipoCliente);
            Console.WriteLine($"Cliente registrado correctamente. Filas afectadas: {filas}");
        }

        private async Task ListarClientesAsync()
        {
            var clientes = await _manager.ListarClientesAsync();

            if (!clientes.Any())
            {
                Console.WriteLine("No hay clientes registrados.");
                return;
            }

            foreach (var cliente in clientes)
            {
                var estado = cliente.Activo ? "Activo" : "Inactivo";
                Console.WriteLine($"ID: {cliente.ClienteId} | {cliente.Nombre} {cliente.Apellido} | Email: {cliente.Email} | Tipo: {cliente.TipoCliente} | Estado: {estado}");
            }
        }

        private async Task ActualizarClienteAsync()
        {
            var clienteId = LeerEntero("Ingrese el id del cliente: ");
            var nombre = LeerTexto("Nuevo nombre: ");
            var apellido = LeerTexto("Nuevo apellido: ");
            var email = LeerTexto("Nuevo email: ");
            var tipoCliente = LeerTipoCliente();

            var filas = await _manager.ActualizarClienteAsync(clienteId, nombre, apellido, email, tipoCliente);
            Console.WriteLine($"Cliente actualizado correctamente. Filas afectadas: {filas}");
        }

        private async Task DesactivarClienteAsync()
        {
            var clienteId = LeerEntero("Ingrese el id del cliente: ");
            var filas = await _manager.DesactivarClienteAsync(clienteId);
            Console.WriteLine($"Cliente desactivado correctamente. Filas afectadas: {filas}");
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

        private static TipoCliente LeerTipoCliente()
        {
            Console.WriteLine("Tipo de cliente:");
            Console.WriteLine("1. Regular");
            Console.WriteLine("2. Corporativo");
            Console.Write("Seleccione tipo: ");
            var valor = Console.ReadLine();

            return valor switch
            {
                "1" => TipoCliente.Regular,
                "2" => TipoCliente.Corporativo,
                _ => throw new ArgumentException("Tipo de cliente no valido.")
            };
        }
    }
}
