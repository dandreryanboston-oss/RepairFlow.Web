# Arquitectura técnica de RepairFlow.Web

## 1. Visión general

RepairFlow.Web es una aplicación ASP.NET Core MVC .NET 10 que utiliza Razor Views para la interfaz autenticada y Razor Pages para el flujo Identity de inicio de sesión.

La solución persiste su información en SQL Server LocalDB mediante Entity Framework Core. La configuración principal se realiza en `RepairFlow.Web/Program.cs` y el modelo relacional se centraliza en `RepairFlow.Web/Data/ApplicationDbContext.cs`.

```mermaid
flowchart TD
	Browser[Navegador web] --> Routing[Enrutamiento ASP.NET Core]
	Routing --> MVC[Controladores MVC]
	Routing --> Identity[Identity Razor Pages]
	MVC --> Validation[Validación de modelos]
	Validation --> ViewModels[ViewModels]
	MVC --> Reportes[ReportesService]
	MVC --> EF[ApplicationDbContext]
	Reportes --> EF
	Identity --> Managers[UserManager / SignInManager / RoleManager]
	Managers --> EF
	EF --> LocalDB[(SQL Server LocalDB\nRepairFlowWebDB)]
```

## 2. Capas

### Presentación

- Razor Views para las vistas MVC.
- Razor Page personalizada en `Areas/Identity/Pages/Account/Login.cshtml`.
- Layout administrativo `_Layout.cshtml`.
- Layout autenticación `_AuthLayout.cshtml`.
- Bootstrap 5.3.3 local y hojas CSS personalizadas `auth.css`, `repairflow.css` y `site.css`.
- JavaScript local para menú móvil, alertas y visibilidad de contraseña.

### Controladores

Los controladores responden por rutas MVC y aplican autorización con roles:

- `DashboardController`
- `ClientesController`
- `MarcasController`
- `EquiposController`
- `TecnicosController`
- `ServiciosController`
- `MaterialesController`
- `OrdenesController`
- `FacturasController`
- `PagosController`
- `GarantiasController`
- `SeguimientosController`
- `ReportesController`

### Servicios

`ReportesService` encapsula las consultas de los 15 informes obligatorios y trabaja de forma asincrónica sobre `ApplicationDbContext`.

### Datos

`ApplicationDbContext` deriva de `IdentityDbContext` y expone los `DbSet` de dominio e Identity.

Las migraciones existentes son:

- `00000000000000_CreateIdentitySchema.cs`
- `20261205033218_CreateRepairFlowDomain.cs`

## 3. Configuración de ejecución

`Program.cs` registra:

- `ApplicationDbContext` con SQL Server.
- `AddDefaultIdentity<IdentityUser>` con `RequireConfirmedAccount = true`.
- `AddRoles<IdentityRole>`.
- `EntityFrameworkStores<ApplicationDbContext>`.
- `ReportesService` como servicio `Scoped`.
- Controladores, vistas, archivos estáticos y Razor Pages.
- `IdentityDataSeeder` al inicio.
- `DomainDataSeeder` al inicio, después del seeder de Identity.

El seeder de dominio se ejecuta únicamente en entorno Development y crea datos ficticios con una condición idempotente basada en números de orden con prefijo `RF-DEMO-`.

## 4. Modelo ER

```mermaid
erDiagram
	ASPNET_USERS {
		string Id PK
		string Email
		string UserName
		bool EmailConfirmed
	}

	ASPNET_ROLES {
		string Id PK
		string Name
	}

	ASPNET_USER_ROLES {
		string UserId FK
		string RoleId FK
	}

	CLIENTE {
		int Id PK
		string Nombre
		string Apellido
		string TipoDocumento
		string NumeroDocumento
		string Correo
		string Telefono
		string Direccion
		datetime FechaRegistro
		bool Activo
	}

	MARCA {
		int Id PK
		string Nombre
		string Descripcion
	}

	EQUIPO {
		int Id PK
		int ClienteId FK
		int MarcaId FK
		string TipoEquipo
		string Modelo
		string NumeroSerie
		datetime FechaRegistro
	}

	TECNICO {
		int Id PK
		string UsuarioId FK
		string Nombre
		string Apellido
		string Especialidad
		string Correo
		bool Activo
	}

	ORDEN_TRABAJO {
		int Id PK
		string NumeroOrden UK
		int EquipoId FK
		int TecnicoId FK
		datetime FechaRecepcion
		datetime FechaInicio
		datetime FechaEstimadaEntrega
		datetime FechaFinalizacion
		datetime FechaEntrega
		string ProblemaReportado
		int Estado
		int Prioridad
	}

	SERVICIO {
		int Id PK
		string Nombre
		decimal Precio
		decimal Costo
		bool Activo
	}

	DETALLE_SERVICIO {
		int Id PK
		int OrdenTrabajoId FK
		int ServicioId FK
		int Cantidad
		decimal PrecioUnitario
		decimal CostoUnitario
	}

	MATERIAL {
		int Id PK
		string Codigo UK
		string Nombre
		int Stock
		int StockMinimo
		decimal CostoUnitario
		decimal PrecioVenta
		bool Activo
	}

	DETALLE_MATERIAL {
		int Id PK
		int OrdenTrabajoId FK
		int MaterialId FK
		int Cantidad
		decimal CostoUnitario
		decimal PrecioUnitario
	}

	FACTURA {
		int Id PK
		string NumeroFactura UK
		int OrdenTrabajoId FK UK
		datetime FechaEmision
		decimal Subtotal
		decimal Descuento
		decimal Impuesto
		decimal Total
		int Estado
	}

	PAGO {
		int Id PK
		int FacturaId FK
		datetime FechaPago
		decimal Monto
		int MetodoPago
	}

	GARANTIA {
		int Id PK
		int OrdenTrabajoId FK
		datetime FechaInicio
		datetime FechaVencimiento
		string Condiciones
		int Estado
	}

	SEGUIMIENTO {
		int Id PK
		int OrdenTrabajoId FK
		string UsuarioId FK
		datetime Fecha
		int EstadoAnterior
		int EstadoNuevo
		string Comentario
	}

	ASPNET_USERS ||--o{ ASPNET_USER_ROLES : asigna
	ASPNET_ROLES ||--o{ ASPNET_USER_ROLES : contiene
	ASPNET_USERS ||--o{ TECNICO : vincula
	ASPNET_USERS ||--o{ SEGUIMIENTO : registra
	CLIENTE ||--o{ EQUIPO : posee
	MARCA ||--o{ EQUIPO : clasifica
	EQUIPO ||--o{ ORDEN_TRABAJO : recibe
	TECNICO o|--o{ ORDEN_TRABAJO : asigna
	ORDEN_TRABAJO ||--o{ DETALLE_SERVICIO : contiene
	SERVICIO ||--o{ DETALLE_SERVICIO : tiene
	ORDEN_TRABAJO ||--o{ DETALLE_MATERIAL : contiene
	MATERIAL ||--o{ DETALLE_MATERIAL : tiene
	ORDEN_TRABAJO ||--|| FACTURA : genera
	FACTURA ||--o{ PAGO : registra
	ORDEN_TRABAJO ||--o{ GARANTIA : tiene
	ORDEN_TRABAJO ||--o{ SEGUIMIENTO : registra
```

## 5. Estados de dominio

### Estados de orden

`Recibida`, `Asignada`, `EnDiagnostico`, `EnReparacion`, `EsperandoRepuestos`, `Reparada`, `Entregada`, `Cerrada`, `Cancelada`.

### Prioridades

`Baja`, `Media`, `Alta`, `Urgente`.

### Estados de factura

`Pendiente`, `PagadaParcialmente`, `Pagada`, `Anulada`.

### Métodos de pago

`Efectivo`, `Transferencia`, `Tarjeta`, `Otro`.

### Estados de garantía

`Activa`, `Vencida`, `Anulada`.

## 6. Flujo de consultas

Las vistas solicitan datos por controladores. Las consultas de lectura utilizan `AsNoTracking` cuando corresponde. Las operaciones críticas usan transacciones EF Core para factura/pago, inventario y seguimientos.

Los DTO o registros se construyen después de materializar resultados escalares cuando una proyección personalizada no puede ser traducida por EF Core.

## 7. Autorización

- `Administrador`: módulos operativos, financieros y reportes completos.
- `Recepcionista`: módulos operativos y comerciales; reportes financieros seleccionados requieren Administrador.
- `Tecnico`: dashboard limitado a órdenes asignadas, cambios de diagnóstico/reparación y seguimiento autorizado.

La navegación oculta enlaces no autorizados, pero la protección real se mantiene en los atributos `[Authorize]` y verificaciones de usuario dentro de controladores.
