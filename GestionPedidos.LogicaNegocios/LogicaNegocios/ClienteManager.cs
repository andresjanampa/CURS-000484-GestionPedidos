using GestionPedidos.Datos.Context;
using GestionPedidos.Datos.Entidades;
using GestionPedidos.Datos.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace GestionPedidos.LogicaNegocios
{
    public class ClienteManager
    {
        public async Task<int> RegistrarClienteAsync(string nombre, string apellido, string email, TipoCliente tipoCliente)
        {
            using var db = new PedidosContext();
            ValidarDatosCliente(nombre, apellido, email);
            var emailLimpio = email.Trim();

            var emailExiste = await db.Clientes
                .AnyAsync(c => c.Email == emailLimpio);

            if (emailExiste)
                throw new InvalidOperationException("Ya existe un cliente registrado con ese email.");

            var cliente = new Cliente
            {
                Nombre = nombre.Trim(),
                Apellido = apellido.Trim(),
                Email = emailLimpio,
                TipoCliente = tipoCliente,
                Activo = true
            };

            await db.Clientes.AddAsync(cliente);
            return await db.SaveChangesAsync();
        }

        public async Task<List<Cliente>> ListarClientesAsync()
        {
            using var db = new PedidosContext();

            return await db.Clientes
                .OrderBy(c => c.Apellido)
                .ThenBy(c => c.Nombre)
                .ToListAsync();
        }

        public async Task<Cliente?> BuscarClientePorIdAsync(int clienteId)
        {
            using var db = new PedidosContext();

            if (clienteId <= 0)
                throw new ArgumentException("El id del cliente debe ser mayor que cero.");

            return await db.Clientes
                .FirstOrDefaultAsync(c => c.ClienteId == clienteId);
        }

        public async Task<int> ActualizarClienteAsync(int clienteId, string nombre, string apellido, string email, TipoCliente tipoCliente)
        {
            using var db = new PedidosContext();

            if (clienteId <= 0)
                throw new ArgumentException("El id del cliente debe ser mayor que cero.");

            ValidarDatosCliente(nombre, apellido, email);
            var emailLimpio = email.Trim();

            var cliente = await db.Clientes.FindAsync(clienteId);

            if (cliente == null)
                throw new InvalidOperationException("El cliente no existe.");

            var emailExiste = await db.Clientes
                .AnyAsync(c => c.Email == emailLimpio && c.ClienteId != clienteId);

            if (emailExiste)
                throw new InvalidOperationException("Ya existe otro cliente registrado con ese email.");

            cliente.Nombre = nombre.Trim();
            cliente.Apellido = apellido.Trim();
            cliente.Email = emailLimpio;
            cliente.TipoCliente = tipoCliente;

            return await db.SaveChangesAsync();
        }

        public async Task<int> DesactivarClienteAsync(int clienteId)
        {
            using var db = new PedidosContext();

            if (clienteId <= 0)
                throw new ArgumentException("El id del cliente debe ser mayor que cero.");

            var cliente = await db.Clientes.FindAsync(clienteId);

            if (cliente == null)
                throw new InvalidOperationException("El cliente no existe.");

            if (!cliente.Activo)
                throw new InvalidOperationException("El cliente ya se encuentra desactivado.");

            cliente.Activo = false;
            return await db.SaveChangesAsync();
        }

        private static void ValidarDatosCliente(string nombre, string apellido, string email)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del cliente es obligatorio.");

            if (string.IsNullOrWhiteSpace(apellido))
                throw new ArgumentException("El apellido del cliente es obligatorio.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("El email del cliente es obligatorio.");

            if (!new EmailAddressAttribute().IsValid(email))
                throw new ArgumentException("El email ingresado no tiene un formato valido.");
        }
    }
}
