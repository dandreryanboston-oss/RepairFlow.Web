using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairFlow.Web.Data;
using RepairFlow.Web.Models.Enums;
using RepairFlow.Web.Models.ViewModels;

namespace RepairFlow.Web.Controllers;

[Authorize]
public class DashboardController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var isTech = User.IsInRole("Tecnico") && !User.IsInRole("Administrador") && !User.IsInRole("Recepcionista");
        var isAdmin = User.IsInRole("Administrador");
        var now = DateTime.UtcNow;

        var orderQuery = context.OrdenesTrabajo.AsNoTracking()
            .Include(o => o.Equipo).ThenInclude(e => e.Cliente)
            .Include(o => o.Tecnico)
            .AsQueryable();

        if (isTech)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            orderQuery = orderQuery.Where(o => o.Tecnico != null && o.Tecnico.UsuarioId == userId);
        }

        var openStates = new[] { EstadoOrden.Recibida, EstadoOrden.Asignada, EstadoOrden.EnDiagnostico, EstadoOrden.EnReparacion, EstadoOrden.EsperandoRepuestos };
        var processStates = new[] { EstadoOrden.EnDiagnostico, EstadoOrden.EnReparacion, EstadoOrden.EsperandoRepuestos };
        var completedStates = new[] { EstadoOrden.Reparada, EstadoOrden.Entregada, EstadoOrden.Cerrada };

        var totalOrders = await orderQuery.CountAsync();
        var openOrders = await orderQuery.CountAsync(o => openStates.Contains(o.Estado));
        var processOrders = await orderQuery.CountAsync(o => processStates.Contains(o.Estado));
        var completedOrders = await orderQuery.CountAsync(o => completedStates.Contains(o.Estado));

        var model = new DashboardViewModel
        {
            TotalOrdenes = totalOrders,
            OrdenesAbiertas = openOrders,
            OrdenesEnProceso = processOrders,
            OrdenesCompletadas = completedOrders
        };

        if (!isTech)
        {
            var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var monthEnd = monthStart.AddMonths(1);

            var invoiceRows = await context.Facturas.AsNoTracking()
                .Where(f => f.Estado != EstadoFactura.Anulada && f.FechaEmision >= monthStart && f.FechaEmision < monthEnd)
                .Select(f => f.Total).ToListAsync();
            model.FacturacionMes = invoiceRows.Sum();

            var invoiceTotals = await context.Facturas.AsNoTracking()
                .Where(f => f.Estado != EstadoFactura.Anulada)
                .Select(f => new { f.Id, f.Total })
                .ToListAsync();
            var paymentTotals = (await context.Pagos.AsNoTracking()
                .GroupBy(p => p.FacturaId)
                .Select(g => new { FacturaId = g.Key, Pagado = g.Sum(p => p.Monto) })
                .ToListAsync())
                .ToDictionary(x => x.FacturaId, x => x.Pagado);

            model.PagosPendientes = invoiceTotals
                .Sum(f => Math.Max(0m, f.Total - paymentTotals.GetValueOrDefault(f.Id, 0m)));

            var today = now.Date;
            model.GarantiasActivas = await context.Garantias.AsNoTracking()
                .CountAsync(g => g.Estado != EstadoGarantia.Anulada && g.FechaInicio <= today && g.FechaVencimiento >= today);

            model.MaterialesStockBajo = await context.Materiales.AsNoTracking()
                .CountAsync(m => m.Activo && m.Stock <= m.StockMinimo);

            var estadoRows = await orderQuery.GroupBy(o => o.Estado)
                .Select(g => new { Estado = g.Key, Cantidad = g.Count() })
                .ToListAsync();
            model.Estados = estadoRows
                .Select(r => new EstadoCantidadItem(r.Estado, r.Cantidad))
                .ToList();

            var technicians = await context.Tecnicos.AsNoTracking()
                .Select(t => new { t.Id, Nombre = t.Nombre + " " + t.Apellido })
                .ToListAsync();

            var assignedRows = await context.OrdenesTrabajo.AsNoTracking()
                .Where(o => o.TecnicoId != null)
                .GroupBy(o => o.TecnicoId!.Value)
                .Select(g => new
                {
                    TecnicoId = g.Key,
                    Asignadas = g.Count(o => o.Estado != EstadoOrden.Cancelada),
                    Completadas = g.Count(o => completedStates.Contains(o.Estado))
                })
                .ToListAsync();

            var assignedByTechnician = assignedRows.ToDictionary(r => r.TecnicoId);
            model.Tecnicos = technicians
                .Select(t =>
                {
                    var counts = assignedByTechnician.GetValueOrDefault(t.Id);
                    return new TecnicoProductividadItem(
                        t.Nombre,
                        counts?.Asignadas ?? 0,
                        counts?.Completadas ?? 0);
                })
                .OrderByDescending(t => t.Completadas)
                .ThenBy(t => t.Tecnico)
                .Take(8)
                .ToList();

            var serviceRows = await context.DetallesServicio.AsNoTracking()
                .Where(d => d.OrdenTrabajo.Estado != EstadoOrden.Cancelada)
                .GroupBy(d => d.Servicio.Nombre)
                .Select(g => new
                {
                    Servicio = g.Key,
                    Cantidad = g.Sum(d => d.Cantidad)
                })
                .OrderByDescending(s => s.Cantidad)
                .ThenBy(s => s.Servicio)
                .Take(8)
                .ToListAsync();
            model.ServiciosFrecuentes = serviceRows
                .Select(r => new ServicioFrecuenciaItem(r.Servicio, r.Cantidad))
                .ToList();

            var materialRows = await context.Materiales.AsNoTracking()
                .Where(m => m.Activo && m.Stock <= m.StockMinimo)
                .OrderBy(m => m.Stock)
                .Take(8)
                .Select(m => new
                {
                    m.Id,
                    m.Codigo,
                    m.Nombre,
                    m.Stock,
                    m.StockMinimo
                })
                .ToListAsync();
            model.MaterialesAlerta = materialRows
                .Select(r => new MaterialAlertaItem(r.Id, r.Codigo, r.Nombre, r.Stock, r.StockMinimo))
                .ToList();

            var warrantyRows = await context.Garantias.AsNoTracking()
                .Where(g => g.Estado != EstadoGarantia.Anulada
                    && g.FechaVencimiento >= today
                    && g.FechaVencimiento <= today.AddDays(30))
                .OrderBy(g => g.FechaVencimiento)
                .Take(8)
                .Select(g => new
                {
                    g.Id,
                    g.OrdenTrabajo.NumeroOrden,
                    ClienteNombre = g.OrdenTrabajo.Equipo.Cliente.Nombre,
                    ClienteApellido = g.OrdenTrabajo.Equipo.Cliente.Apellido,
                    TipoEquipo = g.OrdenTrabajo.Equipo.TipoEquipo,
                    Modelo = g.OrdenTrabajo.Equipo.Modelo,
                    g.FechaVencimiento
                })
                .ToListAsync();
            model.GarantiasProximas = warrantyRows
                .Select(r => new GarantiaProximaItem(
                    r.Id,
                    r.NumeroOrden,
                    r.ClienteNombre + " " + r.ClienteApellido,
                    r.TipoEquipo + " " + r.Modelo,
                    r.FechaVencimiento))
                .ToList();

            var recentRows = await orderQuery
                .OrderByDescending(o => o.FechaRecepcion)
                .Take(8)
                .Select(o => new
                {
                    o.Id,
                    o.NumeroOrden,
                    ClienteNombre = o.Equipo.Cliente.Nombre,
                    ClienteApellido = o.Equipo.Cliente.Apellido,
                    TipoEquipo = o.Equipo.TipoEquipo,
                    Modelo = o.Equipo.Modelo,
                    TecnicoNombre = o.Tecnico != null ? o.Tecnico.Nombre : null,
                    TecnicoApellido = o.Tecnico != null ? o.Tecnico.Apellido : null,
                    o.Estado,
                    o.Prioridad,
                    o.FechaRecepcion
                })
                .ToListAsync();
            model.OrdenesRecientes = recentRows
                .Select(r => new OrdenRecienteItem(
                    r.Id,
                    r.NumeroOrden,
                    r.ClienteNombre + " " + r.ClienteApellido,
                    r.TipoEquipo + " " + r.Modelo,
                    r.TecnicoNombre == null ? "Sin asignar" : r.TecnicoNombre + " " + r.TecnicoApellido,
                    r.Estado,
                    r.Prioridad,
                    r.FechaRecepcion))
                .ToList();

            var firstMonth = monthStart.AddMonths(-11);
            var monthlyOrders = await orderQuery
                .Where(o => o.FechaRecepcion >= firstMonth && o.FechaRecepcion < monthEnd)
                .Select(o => new { o.FechaRecepcion, o.Estado, o.FechaFinalizacion })
                .ToListAsync();

            var activity = new List<MesCantidadItem>();
            for (var i = 0; i < 12; i++)
            {
                var month = firstMonth.AddMonths(i);
                var next = month.AddMonths(1);
                var received = monthlyOrders.Count(o => o.FechaRecepcion >= month && o.FechaRecepcion < next);
                var completed = monthlyOrders.Count(o => o.FechaFinalizacion.HasValue && o.FechaFinalizacion.Value >= month && o.FechaFinalizacion.Value < next && completedStates.Contains(o.Estado));
                activity.Add(new MesCantidadItem(month.ToString("MMM yyyy"), received, completed));
            }
            model.ActividadMensual = activity;
        }

        if (!model.OrdenesRecientes.Any())
        {
            var recentRows = await orderQuery
                .OrderByDescending(o => o.FechaRecepcion)
                .Take(8)
                .Select(o => new
                {
                    o.Id,
                    o.NumeroOrden,
                    ClienteNombre = o.Equipo.Cliente.Nombre,
                    ClienteApellido = o.Equipo.Cliente.Apellido,
                    TipoEquipo = o.Equipo.TipoEquipo,
                    Modelo = o.Equipo.Modelo,
                    TecnicoNombre = o.Tecnico != null ? o.Tecnico.Nombre : null,
                    TecnicoApellido = o.Tecnico != null ? o.Tecnico.Apellido : null,
                    o.Estado,
                    o.Prioridad,
                    o.FechaRecepcion
                })
                .ToListAsync();

            model.OrdenesRecientes = recentRows
                .Select(r => new OrdenRecienteItem(
                    r.Id,
                    r.NumeroOrden,
                    r.ClienteNombre + " " + r.ClienteApellido,
                    r.TipoEquipo + " " + r.Modelo,
                    r.TecnicoNombre == null ? "Sin asignar" : r.TecnicoNombre + " " + r.TecnicoApellido,
                    r.Estado,
                    r.Prioridad,
                    r.FechaRecepcion))
                .ToList();
        }

        ViewData["Title"] = "Panel ejecutivo";
        return View(model);
    }
}
