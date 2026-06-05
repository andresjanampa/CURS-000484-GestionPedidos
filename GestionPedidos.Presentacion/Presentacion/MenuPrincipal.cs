namespace GestionPedidos.Presentacion.Presentacion
{
    public class MenuPrincipal
    {
        private readonly PresentacionCliente _presentacionCliente = new();
        private readonly PresentacionProducto _presentacionProducto = new();
        private readonly PresentacionPedido _presentacionPedido = new();
        private readonly PresentacionReporte _presentacionReporte = new();

        public async Task MostrarAsync()
        {
            string opcion = string.Empty;

            while (opcion != "5")
            {
                Console.WriteLine("\n=========================================");
                Console.WriteLine("      SISTEMA DE GESTION DE PEDIDOS");
                Console.WriteLine("=========================================");
                Console.WriteLine("1. Gestionar clientes");
                Console.WriteLine("2. Gestionar productos");
                Console.WriteLine("3. Gestionar pedidos");
                Console.WriteLine("4. Ver reportes");
                Console.WriteLine("5. Salir");
                Console.Write("\nSeleccione una opcion: ");

                opcion = Console.ReadLine() ?? string.Empty;

                try
                {
                    switch (opcion)
                    {
                        case "1":
                            await _presentacionCliente.MostrarMenuAsync();
                            break;
                        case "2":
                            await _presentacionProducto.MostrarMenuAsync();
                            break;
                        case "3":
                            await _presentacionPedido.MostrarMenuAsync();
                            break;
                        case "4":
                            await _presentacionReporte.MostrarMenuAsync();
                            break;
                        case "5":
                            Console.WriteLine("Saliendo del sistema...");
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
    }
}
