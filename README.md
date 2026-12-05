# RepairFlow.Web

<p align="center">
  <strong>Sistema Integral de Gestión de Órdenes de Trabajo</strong><br/>
  Proyecto final de ASP.NET — Universidad Autónoma del Caribe — 2026
</p>

## Tabla de contenido

1. [Presentación](#1-presentación)
2. [Objetivos](#2-objetivos)
3. [Tecnologías](#3-tecnologías-utilizadas)
4. [Arquitectura](#4-arquitectura-del-sistema)
5. [Estructura del proyecto](#5-estructura-del-proyecto)
6. [Base de datos](#6-base-de-datos)
7. [Roles y permisos](#7-roles-y-permisos)
8. [Módulos funcionales](#8-módulos-del-sistema)
9. [Ciclo de vida de una orden](#9-ciclo-de-vida-de-una-orden-de-trabajo)
10. [Reportes obligatorios](#10-reportes-obligatorios)
11. [Requisitos de instalación](#11-requisitos-de-instalación)
12. [Guía de instalación](#12-guía-de-instalación)
13. [Cuentas de demostración](#13-cuentas-de-demostración)
14. [Datos de demostración](#14-datos-de-demostración)
15. [Seguridad](#15-seguridad)
16. [Pruebas funcionales](#16-pruebas-funcionales)
17. [Solución de problemas](#17-solución-de-problemas)
18. [Conclusiones](#18-conclusiones)
19. [Autor](#19-autor)

## 1. Presentación

**RepairFlow.Web** es una plataforma integral para centralizar la gestión de servicios técnicos de reparación. Permite administrar clientes, marcas, equipos, técnicos, servicios, materiales, órdenes de trabajo, seguimientos, facturas, pagos, garantías y reportes analíticos.

El proyecto fue desarrollado como solución académica con una interfaz en español, diseñada para un taller que requiere trazabilidad operativa, control administrativo y consulta financiera.

## 2. Objetivos

### Objetivo general

Centralizar y automatizar el registro, seguimiento y análisis de órdenes de trabajo técnicas, integrando la gestión de clientes, equipos, recursos, facturación y garantías.

### Objetivos específicos

- Registrar clientes y equipos asociados con información validada.
- Administrar marcas, servicios, materiales, técnicos y inventario.
- Controlar el ciclo completo de reparación desde la recepción hasta el cierre.
- Mantener el historial de cada cambio de estado.
- Registrar consumos históricos de servicios y materiales.
- Generar facturas con cálculo de subtotal, descuento, impuesto y total.
- Registrar pagos parciales o completos y actualizar el estado financiero.
- Identificar garantías vigentes y vencidas mediante fechas reales.
- Proporcionar 15 reportes operativos, financieros y analíticos.
- Separar las capacidades de Administrador, Recepcionista y Técnico.

## 3. Tecnologías utilizadas

| Componente | Versión o tecnología documentada |
|---|---|
| Plataforma web | ASP.NET Core MVC con ASP.NET Core Razor Pages para Identity |
| .NET | .NET 10 |
| Lenguaje | C# compatible con el SDK .NET 10 |
| ORM | Entity Framework Core 10.0.14 |
| Proveedor de datos | Microsoft.EntityFrameworkCore.SqlServer 10.0.14 |
| Base de datos | SQL Server LocalDB, base `RepairFlowWebDB` |
| Autenticación | ASP.NET Core Identity 10.0.14 |
| Interfaz web | Razor Views, HTML5, CSS3 y JavaScript |
| Componentes UI | Bootstrap 5.3.3, assets locales |
| Herramientas | Visual Studio Community 2026 / Visual Studio compatible, NuGet, EF Core Tools |

Paquetes EF Core y Identity observados en `RepairFlow.Web.csproj`:

- `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.14
- `Microsoft.AspNetCore.Identity.UI` 10.0.14
- `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore` 10.0.14
- `Microsoft.EntityFrameworkCore.SqlServer` 10.0.14
- `Microsoft.EntityFrameworkCore.Design` 10.0.14
- `Microsoft.EntityFrameworkCore.Tools` 10.0.14

## 4. Arquitectura del sistema

El proyecto utiliza MVC en la solución principal:

- **Models**: entidades de dominio y modelos de entrada/datos para reportes.
- **Views**: vistas Razor, vistas compartidas, áreas Identity y presentación de reportes.
- **Controllers**: controlan rutas, validaciones, autorización y operaciones de negocio.
- **ViewModels**: transportan datos de formularios y resultados analíticos.
- **Services**: `ReportesService` contiene las consultas y agregaciones de reportes.
- **ApplicationDbContext**: configura Identity, relaciones, índices y precisión decimal.
- **Entity Framework Core**: traduce consultas LINQ a SQL Server.
- **ASP.NET Core Identity**: usuarios, roles, inicio de sesión y permisos.
- **Seeders**: crean roles, cuentas de desarrollo y datos demostrativos idempotentes.

```mermaid
flowchart LR
	U[Usuario por navegador] --> V[Vista Razor / Identity Razor Page]
	V --> C[Controladores MVC]
	C --> VM[ViewModels]
	C --> S[Servicios de reportes]
	C --> I[Managers de Identity]
	C --> DBCTX[ApplicationDbContext]
	S --> DBCTX
	DBCTX --> EF[Entity Framework Core]
	EF --> SQL[(SQL Server LocalDB\nRepairFlowWebDB)]
	I --> SQL
```

## 5. Estructura del proyecto

```text
RepairFlow.Web/
├── RepairFlow.Web.slnx
├── README.md
├── docs/
│   ├── Arquitectura.md
│   ├── ManualUsuario.md
│   └── Pruebas.md
├── .gitignore
└── RepairFlow.Web/
	├── Areas/Identity/Pages/
	│   └── Account/Login.cshtml
	├── Controllers/
	│   ├── DashboardController.cs
	│   ├── ClientesController.cs
	│   ├── MarcasController.cs
	│   ├── EquiposController.cs
	│   ├── TecnicosController.cs
	│   ├── ServiciosController.cs
	│   ├── MaterialesController.cs
	│   ├── OrdenesController.cs
	│   ├── FacturasController.cs
	│   ├── PagosController.cs
	│   ├── GarantiasController.cs
	│   ├── SeguimientosController.cs
	│   └── ReportesController.cs
	├── Data/
	│   ├── ApplicationDbContext.cs
	│   ├── IdentityDataSeeder.cs
	│   ├── DomainDataSeeder.cs
	│   └── Migrations/
	├── Models/
	│   ├── entidades .cs
	│   ├── Enums/
	│   └── ViewModels/
	├── Services/
	│   └── ReportesService.cs
	├── Views/
	│   ├── Shared/
	│   ├── Dashboard/
	│   ├── Reportes/
	│   └── módulos operativos/
	├── wwwroot/css/
	├── wwwroot/js/
	├── appsettings.json
	├── appsettings.Development.json
	└── Properties/launchSettings.json
```

Archivos principales:

- `Program.cs`: configuración de servicios, Identity, EF Core, rutas, seeders y middleware.
- `ApplicationDbContext.cs`: relación y configuración de las entidades.
- `Controllers/`: operaciones HTTP y reglas de autorización.
- `Models/ViewModels/`: entradas de formularios y resultados analíticos sin reemplazar entidades.
- `Views/Shared/_Layout.cshtml`: shell autenticado con navegación por rol.
- `Views/Shared/_AuthLayout.cshtml`: layout exclusivo de autenticación.
- `wwwroot/css/auth.css`: estilos independientes del login.
- `wwwroot/css/repairflow.css`: identidad SaaS del sistema autenticado.

## 6. Base de datos

La cadena real está en `appsettings.json`:

```json
Server=(localdb)\MSSQLLocalDB;Database=RepairFlowWebDB;Trusted_Connection=True;MultipleActiveResultSets=true
```

La implementación contiene 13 entidades de dominio:

| Entidad | Responsabilidad principal |
|---|---|
| `Cliente` | Datos personales y contacto del propietario de equipos |
| `Marca` | Fabricante de equipos |
| `Equipo` | Dispositivo asociado a cliente y marca |
| `Tecnico` | Perfil técnico asociado a un usuario Identity |
| `OrdenTrabajo` | Reparación, estado, fechas, problema y solución |
| `Servicio` | Catálogo de servicios con precio y costo |
| `DetalleServicio` | Servicio histórico consumido por una orden |
| `Material` | Inventario, costo y precio de venta |
| `DetalleMaterial` | Consumo histórico de materiales por orden |
| `Factura` | Totales financieros de una orden |
| `Pago` | Abonos registrados sobre una factura |
| `Garantia` | Cobertura asociada a una reparación |
| `Seguimiento` | Historial de cambios de estado y usuario |

Identity agrega de forma separada usuarios, roles, claims, usuarios por rol y tokens administrados por ASP.NET Core Identity.

### Relaciones principales

- Un cliente posee muchos equipos.
- Una marca posee muchos equipos.
- Un equipo puede tener muchas órdenes de trabajo.
- Un técnico puede tener muchas órdenes asignadas.
- `Tecnico.UsuarioId` apunta a un usuario Identity.
- Una orden puede tener muchos detalles de servicio y material.
- Una factura tiene una relación uno a uno con su orden de trabajo.
- Una factura puede tener muchos pagos.
- Una orden puede tener muchas garantías y seguimientos.
- `Seguimiento.UsuarioId` apunta a un usuario Identity.

```mermaid
erDiagram
	ASPNETUSERS ||--o{ TECNICO : vincula
	ASPNETUSERS ||--o{ SEGUIMIENTO : registra
	CLIENTE ||--o{ EQUIPO : posee
	MARCA ||--o{ EQUIPO : clasifica
	EQUIPO ||--o{ ORDEN_TRABAJO : recibe
	TECNICO ||--o{ ORDEN_TRABAJO : asignado
	ORDEN_TRABAJO ||--o{ DETALLE_SERVICIO : contiene
	SERVICIO ||--o{ DETALLE_SERVICIO : usado
	ORDEN_TRABAJO ||--o{ DETALLE_MATERIAL : consume
	MATERIAL ||--o{ DETALLE_MATERIAL : usado
	ORDEN_TRABAJO ||--|| FACTURA : genera
	FACTURA ||--o{ PAGO : recibe
	ORDEN_TRABAJO ||--o{ GARANTIA : tiene
	ORDEN_TRABAJO ||--o{ SEGUIMIENTO : registra
```

Restricciones relevantes del contexto:

- Documento único por tipo y número de cliente.
- Código único de material.
- Número único de orden.
- Número único de factura.
- Una factura por orden mediante índice único en `OrdenTrabajoId`.
- Relaciones históricas configuradas con eliminación restringida.

## 7. Roles y permisos

| Capacidad | Administrador | Recepcionista | Técnico |
|---|:---:|:---:|:---:|
| Dashboard | Completo, con indicadores financieros | Operativo y comercial autorizado | Solo órdenes asignadas |
| Clientes, marcas y equipos | Sí | Sí | No |
| Técnicos, servicios y materiales | Sí | Sí | Consulta operativa limitada según módulo |
| Crear o asignar órdenes | Sí | Sí | No |
| Modificar órdenes asignadas | Sí | Sí | Sí, en su asignación |
| Acceso directo a otra orden técnica | Sí | Sí | No |
| Facturas y pagos | Sí | Sí | No |
| Garantías | Sí | Sí | Solo consulta indirecta en detalle si corresponde |
| Seguimientos | Sí | Sí | Solo registros/órdenes autorizadas |
| Reportes operativos | Sí | Sí, excepto financieros | No |
| Reportes financieros avanzados | Sí | No | No |
| Administración completa | Sí | Limitada | Limitada |

La autorización se evalúa en el servidor con atributos `[Authorize]` y roles Identity.

## 8. Módulos del sistema

- **Dashboard**: KPIs, actividad mensual, estados, productividad, servicios, órdenes recientes y alertas.
- **Clientes**: búsqueda, creación, edición, detalle y desactivación o eliminación segura.
- **Marcas**: catálogo con prevención de eliminación cuando existen equipos asociados.
- **Equipos**: relación con cliente y marca, filtros y protección por historial.
- **Técnicos**: perfiles asociados a usuarios Identity y relación con órdenes.
- **Servicios**: catálogo, precio, costo y desactivación por historial.
- **Materiales**: stock, mínimo, costo histórico y precio de venta.
- **Órdenes de trabajo**: creación automática, asignación, estados, detalles y seguimiento.
- **Facturación**: factura única por orden, IVA configurable por defecto al 19%, saldo e impresión.
- **Pagos**: registro positivo sin exceder el saldo, actualización automática de estado.
- **Garantías**: vigencia calculada por fechas reales y búsqueda por estado.
- **Seguimientos**: historial cronológico de estados con usuario autenticado.
- **Reportes**: 15 informes con filtros, CSV UTF-8 y impresión del navegador.

## 9. Ciclo de vida de una orden de trabajo

```mermaid
stateDiagram-v2
	[*] --> Recibida
	Recibida --> Asignada
	Recibida --> Cancelada
	Asignada --> EnDiagnostico
	Asignada --> Cancelada
	EnDiagnostico --> EnReparacion
	EnDiagnostico --> EsperandoRepuestos
	EnDiagnostico --> Cancelada
	EnReparacion --> Reparada
	EnReparacion --> EsperandoRepuestos
	EnReparacion --> Cancelada
	EsperandoRepuestos --> EnReparacion
	EsperandoRepuestos --> Cancelada
	Reparada --> Entregada
	Entregada --> Cerrada
```

Flujo operativo:

1. Recepción del equipo y registro del problema.
2. Asignación opcional de técnico.
3. Inicio de diagnóstico.
4. Registro de servicios y materiales antes de facturar.
5. Consumo de inventario mediante transacción.
6. Cambio a reparación o espera de repuestos.
7. Registro de solución y finalización como reparada.
8. Entrega y posterior cierre.
9. Cancelación cuando corresponda antes del cierre.
10. Registro opcional de garantía sobre reparaciones completadas.

Todo cambio válido crea un `Seguimiento` con estado anterior, estado nuevo, fecha, comentario y usuario autenticado.

## 10. Reportes obligatorios

| # | Reporte | Propósito |
|---|---|---|
| 1 | Órdenes abiertas | Órdenes operativamente pendientes |
| 2 | Órdenes cerradas | Órdenes finalizadas por cierre administrativo |
| 3 | Órdenes por técnico | Asignaciones y estados por técnico |
| 4 | Tiempo promedio de reparación | Duración mediante fechas reales de inicio y finalización |
| 5 | Equipos reparados | Equipos distintos y reparaciones completadas |
| 6 | Servicios más frecuentes | Ranking por cantidad y órdenes distintas |
| 7 | Facturación mensual | Facturado, pagado y pendiente por año/mes |
| 8 | Clientes recurrentes | Clientes con al menos dos órdenes no canceladas |
| 9 | Eficiencia por técnico | Finalización, duración y cumplimiento |
| 10 | Costos de reparación | Costos históricos, ingreso neto y margen |
| 11 | Órdenes en proceso | Diagnóstico, reparación y espera de repuestos |
| 12 | Materiales utilizados | Cantidades y costos históricos |
| 13 | Garantías activas | Coberturas vigentes según la fecha actual |
| 14 | Equipos por marca | Equipos, órdenes y reparados por marca |
| 15 | Productividad mensual | Recibidas, completadas, cerradas, servicios y facturación |

Los informes permiten filtros de fecha cuando corresponde, exportación CSV con UTF-8 y impresión mediante el navegador.

## 11. Requisitos de instalación

- Windows 10 u 11.
- Visual Studio Community 2026 o versión compatible con proyectos .NET 10.
- Workloads de Visual Studio: **ASP.NET and web development** y **.NET desktop development** si se requiere.
- .NET 10 SDK.
- SQL Server LocalDB.
- Acceso a NuGet para restaurar paquetes.
- Navegador moderno.
- Visual Studio Package Manager Console o terminal Developer PowerShell.

## 12. Guía de instalación

### 12.1 Ubicación

Abrir la solución desde la raíz del repositorio:

```text
RepairFlow.Web.slnx
```

La aplicación está en:

```text
RepairFlow.Web\RepairFlow.Web.csproj
```

### 12.2 Restaurar NuGet

```powershell
dotnet restore .\RepairFlow.Web.slnx
```

Desde Package Manager Console:

```powershell
Update-Package -reinstall
```

### 12.3 Compilar

```powershell
dotnet build .\RepairFlow.Web.slnx
```

### 12.4 LocalDB

Iniciar SQL Server LocalDB:

```powershell
sqllocaldb start MSSQLLocalDB
sqllocaldb info MSSQLLocalDB
```

No es necesario cambiar la cadena predeterminada si el equipo tiene LocalDB:

```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=RepairFlowWebDB;Trusted_Connection=True;MultipleActiveResultSets=true"
```

### 12.5 Migraciones

Aplicar el esquema existente desde Developer PowerShell:

```powershell
dotnet tool install --global dotnet-ef
dotnet ef database update --project .\RepairFlow.Web\RepairFlow.Web.csproj --startup-project .\RepairFlow.Web\RepairFlow.Web.csproj
```

Desde Package Manager Console:

```powershell
Update-Database -Project RepairFlow.Web -StartupProject RepairFlow.Web
```

No ejecutar `Add-Migration` para usar una instalación reproducible.

### 12.6 Secretos de usuario

El proyecto contiene `UserSecretsId`:

```text
aspnet-RepairFlow.Web-0d4bc30b-23dc-4901-9aef-ecace5e174fb
```

Usar la ruta del proyecto explícita:

```powershell
dotnet user-secrets init --project .\RepairFlow.Web\RepairFlow.Web.csproj
```

Configurar los tres correos y contraseñas según la sección siguiente.

### 12.7 Ejecutar

```powershell
dotnet run --project .\RepairFlow.Web\RepairFlow.Web.csproj --launch-profile https
```

URLs configuradas:

- HTTPS: `https://localhost:7042`
- HTTP: `http://localhost:5005`

## 13. Cuentas de demostración

Correos esperados:

- `admin@repairflow.com`
- `recepcion@repairflow.com`
- `tecnico@repairflow.com`

Como las contraseñas no deben almacenarse en el repositorio, se configuran con secretos locales:

```powershell
dotnet user-secrets set "DemoUsers:Administrador:Email" "admin@repairflow.com" --project .\RepairFlow.Web\RepairFlow.Web.csproj
dotnet user-secrets set "DemoUsers:Administrador:Password" "<CONTRASEÑA_ADMIN_LOCAL>" --project .\RepairFlow.Web\RepairFlow.Web.csproj

dotnet user-secrets set "DemoUsers:Recepcionista:Email" "recepcion@repairflow.com" --project .\RepairFlow.Web\RepairFlow.Web.csproj
dotnet user-secrets set "DemoUsers:Recepcionista:Password" "<CONTRASEÑA_RECEPCION_LOCAL>" --project .\RepairFlow.Web\RepairFlow.Web.csproj

dotnet user-secrets set "DemoUsers:Tecnico:Email" "tecnico@repairflow.com" --project .\RepairFlow.Web\RepairFlow.Web.csproj
dotnet user-secrets set "DemoUsers:Tecnico:Password" "<CONTRASEÑA_TECNICO_LOCAL>" --project .\RepairFlow.Web\RepairFlow.Web.csproj
```

Las contraseñas locales deben cumplir las reglas de Identity de ASP.NET Core: mayúscula, minúscula, dígito y longitud mínima; se recomienda usar una contraseña única por rol y no escribirlas en Git.

Los nombres y roles predeterminados están en `IdentityDataSeeder.cs`.

## 14. Datos de demostración

El `DomainDataSeeder` está diseñado para ejecutar solo en entorno `Development` y evitar duplicados mediante sus identificadores demostrativos.

Programación incluida:

| Recurso | Cantidad programada |
|---|---:|
| Clientes | 30 |
| Marcas | 8 |
| Equipos | 40 |
| Técnicos | 6 |
| Servicios | 12 |
| Materiales | 20 |
| Órdenes de trabajo | 100 |

Los registros incluyen nombres colombianos ficticios, COP, fechas de los últimos 12 meses, estados diversos, prioridades, clientes recurrentes, técnicos distintos, facturas, pagos, garantías y seguimientos.

Estas cantidades corresponden a datos **programados** por el seeder. La cantidad disponible en una instalación debe verificarse contra la base LocalDB real. Las cuentas de desarrollo son un mecanismo separado y no deben considerarse datos de dominio.

## 15. Seguridad

- ASP.NET Core Identity para autenticación y roles.
- Contraseñas protegidas con el hashing de Identity.
- Confirmación de cuenta exigida por la configuración actual de `AddDefaultIdentity`.
- Bloqueo de intentos configurado en el login personalizado.
- Protección anti-forgery en formularios POST.
- Validación de modelos en servidor y anotaciones de validación.
- User secrets fuera del control de Git.
- Técnicos limitados a sus órdenes mediante comprobación de `UsuarioId`.
- Acciones financieras restringidas a Administrador y Recepcionista según controladores.
- Reportes financieros separados de reportes operativos.
- Facturas y órdenes cerradas protegidas contra modificaciones no autorizadas.
- Eliminación restringida por referencias históricas o financieras.
- Inventario actualizado de forma transaccional al consumir o revertir materiales.

## 16. Pruebas funcionales

No se incluyen aquí resultados de pruebas automáticas no ejecutadas. Se recomienda una prueba manual siguiendo `docs/Pruebas.md`.

## 17. Solución de problemas

### LocalDB no inicia

```powershell
sqllocaldb stop MSSQLLocalDB
sqllocaldb start MSSQLLocalDB
```

### Secretos faltantes

Verifique:

```powershell
dotnet user-secrets list --project .\RepairFlow.Web\RepairFlow.Web.csproj
```

Debe contener los tres correos y las tres contraseñas configuradas con las claves `DemoUsers:<Rol>:Email` y `DemoUsers:<Rol>:Password`.

### Migraciones pendientes

```powershell
dotnet ef database update --project .\RepairFlow.Web\RepairFlow.Web.csproj --startup-project .\RepairFlow.Web\RepairFlow.Web.csproj
```

### Certificado HTTPS

```powershell
dotnet dev-certs https --trust
```

### Conflictos de puerto

Cambie o termine el perfil que usa el puerto configurado en `Properties/launchSettings.json`. Los perfiles actuales usan 5005 HTTP y 7042 HTTPS.

### Restauración NuGet

```powershell
dotnet restore .\RepairFlow.Web.slnx --force
```

### Errores de compilación Razor

Revise los archivos `.cshtml`, cierre explícitamente `@if`, `@foreach` y bloques `@{ }`, y evite editar archivos generados bajo `obj/`.

## 18. Conclusiones

RepairFlow demuestra la integración de ASP.NET Core MVC, Razor Pages, Identity, Entity Framework Core y SQL Server LocalDB en una solución académica real. Permite centralizar operaciones técnicas y financieras, aplicar permisos por rol, mantener trazabilidad histórica y generar reportes ejecutivos sin perder la separación entre presentación, controladores, datos y reglas de negocio.

## 19. Autor

**D’Andre Ryan Boston**  
Ingeniería de Sistemas  
Universidad Autónoma del Caribe  
Proyecto final ASP.NET  
Proyecto 15 — Órdenes de Trabajo  
2026
