using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RepairFlow.Web.Data;
using RepairFlow.Web.Models;
using RepairFlow.Web.Models.Enums;
using RepairFlow.Web.Models.ViewModels;

namespace RepairFlow.Web.Controllers;

[Authorize]
public class OrdenesController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index(string? search, EstadoOrden? estado, PrioridadOrden? prioridad)
    {
        var q = context.OrdenesTrabajo.Include(o => o.Equipo).ThenInclude(e => e.Cliente)
            .Include(o => o.Tecnico).Include(o => o.Factura).AsQueryable();

        if (User.IsInRole("Tecnico") && !User.IsInRole("Administrador") && !User.IsInRole("Recepcionista"))
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            q = q.Where(o => o.Tecnico != null && o.Tecnico.UsuarioId == userId);
        }
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(o => o.NumeroOrden.Contains(search) || o.ProblemaReportado.Contains(search) || o.Equipo.Modelo.Contains(search) || o.Equipo.Cliente.Nombre.Contains(search) || o.Equipo.Cliente.Apellido.Contains(search));
        if (estado.HasValue) q = q.Where(o => o.Estado == estado.Value);
        if (prioridad.HasValue) q = q.Where(o => o.Prioridad == prioridad.Value);

        ViewBag.Estados = new SelectList(Enum.GetValues<EstadoOrden>(), estado);
        ViewBag.Prioridades = new SelectList(Enum.GetValues<PrioridadOrden>(), prioridad);
        ViewBag.Search = search;
        return View(await q.OrderByDescending(o => o.FechaRecepcion).AsNoTracking().ToListAsync());
    }

    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Create()
    {
        await LoadCreateDropdowns();
        return View(new OrdenInputModel { FechaRecepcion = DateTime.Now, FechaEstimadaEntrega = DateTime.Today.AddDays(5) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Create(OrdenInputModel m)
    {
        if (!ModelState.IsValid) { await LoadCreateDropdowns(); return View(m); }
        if (!await context.Equipos.AnyAsync(e => e.Id == m.EquipoId)) { ModelState.AddModelError(nameof(m.EquipoId), "Equipo no válido."); await LoadCreateDropdowns(); return View(m); }
        if (m.TecnicoId.HasValue && !await context.Tecnicos.AnyAsync(t => t.Id == m.TecnicoId && t.Activo)) { ModelState.AddModelError(nameof(m.TecnicoId), "Técnico no válido."); await LoadCreateDropdowns(); return View(m); }

        var prefix = $"RF-{DateTime.Now:yyyy}-";
        var count = await context.OrdenesTrabajo.CountAsync(o => o.NumeroOrden.StartsWith(prefix));
        string number;
        do { count++; number = prefix + count.ToString("D6"); }
        while (await context.OrdenesTrabajo.AnyAsync(o => o.NumeroOrden == number));

        var estado = m.TecnicoId.HasValue ? EstadoOrden.Asignada : EstadoOrden.Recibida;
        var order = new OrdenTrabajo
        {
            NumeroOrden = number,
            EquipoId = m.EquipoId,
            TecnicoId = m.TecnicoId,
            FechaRecepcion = m.FechaRecepcion,
            FechaInicio = estado == EstadoOrden.Asignada ? DateTime.UtcNow : null,
            FechaEstimadaEntrega = m.FechaEstimadaEntrega,
            ProblemaReportado = m.ProblemaReportado.Trim(),
            Diagnostico = m.Diagnostico?.Trim(),
            Solucion = m.Solucion?.Trim(),
            Observaciones = m.Observaciones?.Trim(),
            Estado = estado,
            Prioridad = m.Prioridad
        };

        await using var tx = await context.Database.BeginTransactionAsync();
        context.OrdenesTrabajo.Add(order);
        await context.SaveChangesAsync();
        context.Seguimientos.Add(new Seguimiento
        {
            OrdenTrabajoId = order.Id,
            UsuarioId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value,
            Fecha = DateTime.UtcNow,
            EstadoAnterior = EstadoOrden.Recibida,
            EstadoNuevo = estado,
            Comentario = "Orden registrada y, cuando aplica, asignada a un técnico."
        });
        await context.SaveChangesAsync();
        await tx.CommitAsync();

        TempData["Success"] = $"Orden {order.NumeroOrden} creada correctamente.";
        return RedirectToAction(nameof(Details), new { id = order.Id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await context.OrdenesTrabajo
            .Include(o => o.Equipo).ThenInclude(e => e.Cliente)
            .Include(o => o.Equipo).ThenInclude(e => e.Marca)
            .Include(o => o.Tecnico)
            .Include(o => o.Factura).ThenInclude(f => f!.Pagos)
            .Include(o => o.DetallesServicio).ThenInclude(d => d.Servicio)
            .Include(o => o.DetallesMaterial).ThenInclude(d => d.Material)
            .Include(o => o.Seguimientos)
            .Include(o => o.Garantias)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound();
        if (!await CanModifyOrder(order)) return Forbid();

        ViewBag.Servicios = new SelectList(await context.Servicios.Where(s => s.Activo).OrderBy(s => s.Nombre).AsNoTracking().ToListAsync(), "Id", "Nombre");
        ViewBag.Materiales = new SelectList(await context.Materiales.Where(m => m.Activo).OrderBy(m => m.Nombre).AsNoTracking().ToListAsync(), "Id", "Nombre");
        ViewBag.Estados = Enum.GetValues<EstadoOrden>();
        return View(order);
    }

    [Authorize(Roles = "Administrador,Recepcionista")]
    public async Task<IActionResult> Edit(int id)
    {
        var order = await context.OrdenesTrabajo.FindAsync(id);
        if (order is null) return NotFound();
        if (IsClosed(order)) { TempData["Error"] = "Las órdenes cerradas, entregadas o canceladas no pueden modificarse."; return RedirectToAction(nameof(Details), new { id }); }
        await LoadCreateDropdowns();
        return View(new OrdenInputModel
        {
            Id = order.Id, EquipoId = order.EquipoId, TecnicoId = order.TecnicoId,
            FechaRecepcion = order.FechaRecepcion, FechaEstimadaEntrega = order.FechaEstimadaEntrega,
            ProblemaReportado = order.ProblemaReportado, Diagnostico = order.Diagnostico,
            Solucion = order.Solucion, Observaciones = order.Observaciones,
            Estado = order.Estado, Prioridad = order.Prioridad
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista,Tecnico")]
    public async Task<IActionResult> Edit(OrdenInputModel m)
    {
        var order = await context.OrdenesTrabajo.Include(o => o.Tecnico).FirstOrDefaultAsync(o => o.Id == m.Id);
        if (order is null) return NotFound();
        if (!await CanModifyOrder(order)) return Forbid();
        if (IsClosed(order)) { TempData["Error"] = "La orden no puede modificarse en su estado actual."; return RedirectToAction(nameof(Details), new { id = order.Id }); }
        if (!ModelState.IsValid) { await LoadCreateDropdowns(); return View(m); }

        if (User.IsInRole("Tecnico") && !User.IsInRole("Administrador") && !User.IsInRole("Recepcionista") && order.Tecnico?.UsuarioId == User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value)
        {
            order.Diagnostico = m.Diagnostico?.Trim(); order.Solucion = m.Solucion?.Trim(); order.Observaciones = m.Observaciones?.Trim();
        }
        else if (User.IsInRole("Administrador") || User.IsInRole("Recepcionista"))
        {
            if (!await context.Equipos.AnyAsync(e => e.Id == m.EquipoId)) { ModelState.AddModelError(nameof(m.EquipoId), "Equipo no válido."); await LoadCreateDropdowns(); return View(m); }
            order.EquipoId = m.EquipoId; order.TecnicoId = m.TecnicoId; order.FechaEstimadaEntrega = m.FechaEstimadaEntrega;
            order.ProblemaReportado = m.ProblemaReportado.Trim(); order.Diagnostico = m.Diagnostico?.Trim();
            order.Solucion = m.Solucion?.Trim(); order.Observaciones = m.Observaciones?.Trim(); order.Prioridad = m.Prioridad;
        }
        await context.SaveChangesAsync();
        TempData["Success"] = "Orden actualizada.";
        return RedirectToAction(nameof(Details), new { id = order.Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista,Tecnico")]
    public async Task<IActionResult> CambiarEstado(int id, CambioEstadoModel m)
    {
        var order = await context.OrdenesTrabajo.Include(o => o.Tecnico).FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound();
        if (!await CanModifyOrder(order)) return Forbid();
        if (!IsValidTransition(order.Estado, m.EstadoNuevo)) { TempData["Error"] = "La transición de estado no está permitida."; return RedirectToAction(nameof(Details), new { id }); }

        var previous = order.Estado;
        await using var tx = await context.Database.BeginTransactionAsync();
        order.Estado = m.EstadoNuevo;
        var now = DateTime.UtcNow;
        if (order.FechaInicio is null && m.EstadoNuevo is not EstadoOrden.Recibida and not EstadoOrden.Cancelada) order.FechaInicio = now;
        if (m.EstadoNuevo is EstadoOrden.Reparada) order.FechaFinalizacion = now;
        if (m.EstadoNuevo is EstadoOrden.Entregada or EstadoOrden.Cerrada) order.FechaEntrega = now;

        context.Seguimientos.Add(new Seguimiento
        {
            OrdenTrabajoId = order.Id,
            UsuarioId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value,
            Fecha = now,
            EstadoAnterior = previous,
            EstadoNuevo = m.EstadoNuevo,
            Comentario = string.IsNullOrWhiteSpace(m.Comentario) ? "Cambio de estado registrado." : m.Comentario.Trim()
        });
        await context.SaveChangesAsync();
        await tx.CommitAsync();
        TempData["Success"] = "Estado actualizado.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista,Tecnico")]
    public async Task<IActionResult> AgregarServicio(int id, DetalleServicioInputModel m)
    {
        var order = await context.OrdenesTrabajo.Include(o => o.Factura).Include(o => o.Tecnico).FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound();
        if (!await CanModifyOrder(order) || order.Factura is not null || IsClosed(order)) { TempData["Error"] = "No se pueden modificar detalles antes de cerrar la facturación."; return RedirectToAction(nameof(Details), new { id }); }
        var service = await context.Servicios.FindAsync(m.ServicioId);
        if (service is null || !service.Activo) { TempData["Error"] = "Servicio no disponible."; return RedirectToAction(nameof(Details), new { id }); }
        context.DetallesServicio.Add(new DetalleServicio { OrdenTrabajoId = id, ServicioId = service.Id, Cantidad = m.Cantidad, PrecioUnitario = Round(service.Precio), CostoUnitario = Round(service.Costo) });
        await context.SaveChangesAsync(); TempData["Success"] = "Servicio agregado."; return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista,Tecnico")]
    public async Task<IActionResult> AgregarMaterial(int id, DetalleMaterialInputModel m)
    {
        var order = await context.OrdenesTrabajo.Include(o => o.Factura).Include(o => o.Tecnico).FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound();
        if (!await CanModifyOrder(order) || order.Factura is not null || IsClosed(order)) { TempData["Error"] = "No se pueden modificar detalles antes de cerrar la facturación."; return RedirectToAction(nameof(Details), new { id }); }
        var material = await context.Materiales.FindAsync(m.MaterialId);
        if (material is null || !material.Activo || material.Stock < m.Cantidad) { TempData["Error"] = "Stock insuficiente o material no disponible."; return RedirectToAction(nameof(Details), new { id }); }

        await using var tx = await context.Database.BeginTransactionAsync();
        context.DetallesMaterial.Add(new DetalleMaterial { OrdenTrabajoId = id, MaterialId = material.Id, Cantidad = m.Cantidad, CostoUnitario = Round(material.CostoUnitario), PrecioUnitario = Round(material.PrecioVenta) });
        material.Stock -= m.Cantidad;
        await context.SaveChangesAsync(); await tx.CommitAsync();
        TempData["Success"] = "Material agregado y inventario actualizado.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista,Tecnico")]
    public async Task<IActionResult> EliminarDetalleServicio(int id, int detalleId)
    {
        var order = await context.OrdenesTrabajo.Include(o => o.Factura).Include(o => o.Tecnico).FirstOrDefaultAsync(o => o.Id == id);
        var detail = await context.DetallesServicio.FindAsync(detalleId);
        if (order is null || detail is null || detail.OrdenTrabajoId != id) return NotFound();
        if (!await CanModifyOrder(order) || order.Factura is not null || IsClosed(order)) { TempData["Error"] = "No puede eliminarse el detalle en este estado."; return RedirectToAction(nameof(Details), new { id }); }
        context.DetallesServicio.Remove(detail); await context.SaveChangesAsync(); TempData["Success"] = "Servicio eliminado."; return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Recepcionista,Tecnico")]
    public async Task<IActionResult> EliminarDetalleMaterial(int id, int detalleId)
    {
        var order = await context.OrdenesTrabajo.Include(o => o.Factura).Include(o => o.Tecnico).FirstOrDefaultAsync(o => o.Id == id);
        var detail = await context.DetallesMaterial.Include(d => d.Material).FirstOrDefaultAsync(d => d.Id == detalleId);
        if (order is null || detail is null || detail.OrdenTrabajoId != id) return NotFound();
        if (!await CanModifyOrder(order) || order.Factura is not null || IsClosed(order)) { TempData["Error"] = "No puede eliminarse el detalle en este estado."; return RedirectToAction(nameof(Details), new { id }); }
        await using var tx = await context.Database.BeginTransactionAsync();
        detail.Material.Stock += detail.Cantidad; context.DetallesMaterial.Remove(detail);
        await context.SaveChangesAsync(); await tx.CommitAsync(); TempData["Success"] = "Material eliminado y inventario revertido."; return RedirectToAction(nameof(Details), new { id });
    }

    private async Task<bool> CanModifyOrder(OrdenTrabajo order)
    {
        if (User.IsInRole("Administrador") || User.IsInRole("Recepcionista")) return true;
        if (!User.IsInRole("Tecnico") || order.Tecnico is null) return false;
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        return order.Tecnico.UsuarioId == userId;
    }

    private async Task LoadCreateDropdowns()
    {
        ViewBag.Equipos = new SelectList(await context.Equipos.Include(e => e.Cliente).Include(e => e.Marca).OrderBy(e => e.Modelo).AsNoTracking().ToListAsync(), "Id", "Modelo");
        ViewBag.Tecnicos = new SelectList(await context.Tecnicos.Where(t => t.Activo).OrderBy(t => t.Apellido).AsNoTracking().ToListAsync(), "Id", "Apellido");
    }

    private static bool IsClosed(OrdenTrabajo order) => order.Estado is EstadoOrden.Cerrada or EstadoOrden.Entregada or EstadoOrden.Cancelada;

    private static bool IsValidTransition(EstadoOrden current, EstadoOrden next) => (current, next) switch
    {
        (EstadoOrden.Recibida, EstadoOrden.Asignada) => true,
        (EstadoOrden.Recibida, EstadoOrden.Cancelada) => true,
        (EstadoOrden.Asignada, EstadoOrden.EnDiagnostico) => true,
        (EstadoOrden.Asignada, EstadoOrden.Cancelada) => true,
        (EstadoOrden.EnDiagnostico, EstadoOrden.EnReparacion) => true,
        (EstadoOrden.EnDiagnostico, EstadoOrden.EsperandoRepuestos) => true,
        (EstadoOrden.EnDiagnostico, EstadoOrden.Cancelada) => true,
        (EstadoOrden.EnReparacion, EstadoOrden.Reparada) => true,
        (EstadoOrden.EnReparacion, EstadoOrden.EsperandoRepuestos) => true,
        (EstadoOrden.EnReparacion, EstadoOrden.Cancelada) => true,
        (EstadoOrden.EsperandoRepuestos, EstadoOrden.EnReparacion) => true,
        (EstadoOrden.EsperandoRepuestos, EstadoOrden.Cancelada) => true,
        (EstadoOrden.Reparada, EstadoOrden.Entregada) => true,
        (EstadoOrden.Entregada, EstadoOrden.Cerrada) => true,
        _ => false
    };

    private static decimal Round(decimal value) => decimal.Round(value, 2, MidpointRounding.AwayFromZero);
}
