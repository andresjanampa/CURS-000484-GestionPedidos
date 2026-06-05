# Sistema de Gestion de Pedidos

Proyecto final del curso **.NET 10 & C# 14 - Foundations**.

## Descripcion

Sistema de consola desarrollado en C# para gestionar clientes, productos y pedidos. La aplicacion permite registrar clientes y productos, crear pedidos, agregar productos, validar stock, confirmar pedidos, descontar inventario, cancelar pedidos confirmados restaurando stock y consultar reportes.

El proyecto esta disenado para demostrar un flujo funcional completo, no solo operaciones CRUD.

## Objetivo

Construir una aplicacion pequena, completa y bien organizada que evidencie:

- Programacion orientada a objetos.
- Uso de clases y entidades.
- Persistencia con EF Core.
- Consultas LINQ.
- Operaciones asincronas con async/await.
- Validaciones de datos.
- Manejo de errores.
- Separacion simple de responsabilidades.

## Tecnologias usadas

- .NET 10
- C# 14
- Aplicacion de consola
- Entity Framework Core 10.0.3
- SQL Server LocalDB
- LINQ
- Git

## Estructura de la solucion

```text
GestionPedidos/
│
├── GestionPedidos.slnx
│
├── GestionPedidos.Presentacion/
│   ├── Program.cs
│   └── Presentacion/
│       ├── MenuPrincipal.cs
│       ├── PresentacionCliente.cs
│       ├── PresentacionProducto.cs
│       ├── PresentacionPedido.cs
│       └── PresentacionReporte.cs
│
├── GestionPedidos.LogicaNegocios/
│   └── LogicaNegocios/
│       ├── ClienteManager.cs
│       ├── ProductoManager.cs
│       ├── PedidoManager.cs
│       └── ReporteManager.cs
│
└── GestionPedidos.Datos/
    └── Datos/
        ├── Context/
        │   └── PedidosContext.cs
        ├── Entidades/
        │   ├── Cliente.cs
        │   ├── Producto.cs
        │   ├── Pedido.cs
        │   └── DetallePedido.cs
        ├── Enums/
        │   ├── TipoCliente.cs
        │   └── EstadoPedido.cs
        └── Migrations/
```

## Flujo funcional principal

1. Registrar un cliente.
2. Registrar productos con precio y stock.
3. Crear un pedido para un cliente activo.
4. Agregar productos al pedido.
5. Validar cantidades y stock disponible.
6. Calcular subtotal, descuento y total.
7. Confirmar pedido.
8. Descontar stock de productos.
9. Consultar el pedido y los reportes.
10. Cancelar pedido confirmado y restaurar stock.

## Reglas de negocio

### Clientes

- El nombre, apellido y email son obligatorios.
- El email debe tener formato valido.
- No se permite registrar dos clientes con el mismo email.
- Solo clientes activos pueden crear pedidos.
- Los clientes se desactivan, no se eliminan fisicamente.

### Productos

- El nombre es obligatorio.
- El precio debe ser mayor que cero.
- El stock no puede ser negativo.
- No se permite registrar dos productos con el mismo nombre.
- Solo productos activos pueden agregarse a pedidos.
- Los productos se desactivan, no se eliminan fisicamente.

### Pedidos

- Todo pedido inicia en estado `Pendiente`.
- Solo los pedidos pendientes pueden recibir productos.
- No se puede confirmar un pedido sin productos.
- No se puede confirmar si algun producto no tiene stock suficiente.
- Al confirmar un pedido se descuenta stock.
- Un pedido confirmado no puede recibir nuevos productos.
- Al cancelar un pedido confirmado se restaura el stock.
- Un pedido cancelado no puede cancelarse nuevamente.

### Descuentos

- Cliente regular:
  - 5% si el subtotal es mayor o igual a 500.
- Cliente corporativo:
  - 10% por defecto.
  - 15% si el subtotal es mayor o igual a 1000.

## Entidades principales

### Cliente

- `ClienteId`
- `Nombre`
- `Apellido`
- `Email`
- `TipoCliente`
- `Activo`
- `Pedidos`

### Producto

- `ProductoId`
- `Nombre`
- `Precio`
- `Stock`
- `Activo`
- `DetallesPedido`

### Pedido

- `PedidoId`
- `ClienteId`
- `Cliente`
- `FechaCreacion`
- `EstadoPedido`
- `Subtotal`
- `Descuento`
- `Total`
- `Detalles`

### DetallePedido

- `DetallePedidoId`
- `PedidoId`
- `Pedido`
- `ProductoId`
- `Producto`
- `Cantidad`
- `PrecioUnitario`
- `Subtotal`

## Reportes LINQ implementados

El sistema incluye reportes construidos con LINQ:

- Pedidos confirmados.
- Productos con bajo stock.
- Total vendido por cliente.
- Productos mas vendidos.

Estos reportes usan operaciones como:

- `Where`
- `GroupBy`
- `Select`
- `Sum`
- `OrderBy`
- `OrderByDescending`

## Uso de EF Core

El proyecto usa EF Core con enfoque Code First:

- `PedidosContext` hereda de `DbContext`.
- Las entidades se exponen mediante `DbSet`.
- Las relaciones se configuran en `OnModelCreating`.
- Se usa SQL Server LocalDB como proveedor.
- La base de datos se genera mediante migraciones.

Cadena de conexion usada:

```csharp
Server=(localdb)\mssqllocaldb;Database=GestionPedidosDb;Trusted_Connection=True;
```

## Uso de async/await

Las operaciones de acceso a datos se implementan de forma asincrona usando EF Core:

- `AddAsync`
- `FindAsync`
- `FirstOrDefaultAsync`
- `AnyAsync`
- `ToListAsync`
- `SaveChangesAsync`

Los metodos principales de los managers retornan `Task`, `Task<T>` o `Task<List<T>>`.

## Manejo de errores y validaciones

La aplicacion valida datos desde la capa de presentacion y desde la logica de negocio.

Ejemplos:

- Campos vacios.
- Email invalido.
- Precio menor o igual a cero.
- Stock negativo.
- Cantidad menor o igual a cero.
- Cliente inexistente.
- Producto inexistente.
- Stock insuficiente.
- Pedido confirmado o cancelado no modificable.

Los errores controlables se manejan con `try/catch` en los menus y se muestran como mensajes claros al usuario.

## Instrucciones de ejecucion

### 1. Restaurar paquetes

```powershell
dotnet restore GestionPedidos.slnx
```

### 2. Compilar

```powershell
dotnet build GestionPedidos.slnx
```

### 3. Crear o actualizar la base de datos

```powershell
dotnet ef database update --project GestionPedidos.Datos --startup-project GestionPedidos.Presentacion
```

### 4. Ejecutar

```powershell
dotnet run --project GestionPedidos.Presentacion
```

## Comandos de migracion y base de datos

Instalar o actualizar la herramienta de EF Core:

```powershell
dotnet tool update --global dotnet-ef --version 10.0.3
```

Crear migracion inicial:

```powershell
dotnet ef migrations add InitialCreate --project GestionPedidos.Datos --startup-project GestionPedidos.Presentacion --output-dir Datos/Migrations
```

Actualizar base de datos:

```powershell
dotnet ef database update --project GestionPedidos.Datos --startup-project GestionPedidos.Presentacion
```

Recrear base de datos para pruebas:

```powershell
dotnet ef database drop --force --project GestionPedidos.Datos --startup-project GestionPedidos.Presentacion
dotnet ef database update --project GestionPedidos.Datos --startup-project GestionPedidos.Presentacion
```

## Como demostrar el flujo en la exposicion

1. Ejecutar la aplicacion.
2. Registrar un cliente regular.
3. Registrar un cliente corporativo.
4. Registrar productos con stock y precio.
5. Crear un pedido para un cliente.
6. Agregar productos al pedido.
7. Intentar agregar cantidad invalida para mostrar validacion.
8. Intentar agregar cantidad mayor al stock para mostrar regla de negocio.
9. Ver detalle del pedido y explicar subtotal, descuento y total.
10. Confirmar pedido.
11. Listar productos y mostrar que el stock se desconto.
12. Intentar agregar producto al pedido confirmado y mostrar que el sistema lo impide.
13. Cancelar pedido confirmado y mostrar que el stock se restaura.
14. Ejecutar reportes LINQ.

## Checklist contra rubrica

| Criterio | Evidencia en el proyecto |
|---|---|
| Flujo funcional | Crear pedido, agregar productos, validar stock, confirmar, descontar stock, cancelar y restaurar stock |
| Logica y control | Condiciones por estado de pedido, stock, tipo de cliente, cantidad y reglas de descuento |
| Modelado de clases | Entidades `Cliente`, `Producto`, `Pedido`, `DetallePedido` |
| LINQ | Reportes en `ReporteManager` |
| EF Core | `PedidosContext`, `DbSet`, relaciones, migraciones y SQL Server LocalDB |
| Async/Await | Managers con operaciones EF Core asincronas |
| Manejo de errores | `try/catch`, `InvalidOperationException`, `ArgumentException` |
| Validaciones | Presentacion y logica de negocio validan datos y reglas |
| Organizacion del codigo | Tres proyectos: presentacion, logica de negocios y datos |
| Valor agregado | Descuentos, reportes, bajo stock y cancelacion con restauracion de stock |

