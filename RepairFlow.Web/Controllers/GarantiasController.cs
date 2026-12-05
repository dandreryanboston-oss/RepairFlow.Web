using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RepairFlow.Web.Data;
using RepairFlow.Web.Models;
using RepairFlow.Web.Models.Enums;
using RepairFlow.Web.Models.ViewModels;

namespace RepairFlow.Web.Controllers;

[Authorize(Roles="Administrador,Recepcionista")]
public class GarantiasController(ApplicationDbContext context):Controller
{
    public async Task<IActionResult> Index(string? search,EstadoGarantia? estado){var q=context.Garantias.Include(g=>g.OrdenTrabajo).ThenInclude(o=>o.Equipo).ThenInclude(e=>e.Cliente).AsQueryable();if(!string.IsNullOrWhiteSpace(search))q=q.Where(g=>g.OrdenTrabajo.NumeroOrden.Contains(search)||g.OrdenTrabajo.Equipo.Cliente.Nombre.Contains(search)||g.OrdenTrabajo.Equipo.Cliente.Apellido.Contains(search)||g.OrdenTrabajo.Equipo.Modelo.Contains(search));if(estado.HasValue)q=q.Where(g=>g.Estado==estado.Value);ViewBag.Search=search;ViewBag.Estados=new SelectList(Enum.GetValues<EstadoGarantia>(),estado);var items=await q.OrderByDescending(g=>g.FechaInicio).AsNoTracking().ToListAsync();foreach(var g in items){g.Estado=g.FechaVencimiento.Date>=DateTime.Today?EstadoGarantia.Activa:EstadoGarantia.Vencida;}return View(items);}
    public async Task<IActionResult> Create(int? ordenTrabajoId){await LoadOrders(ordenTrabajoId);return View(new GarantiaInputModel{OrdenTrabajoId=ordenTrabajoId??0,FechaInicio=DateTime.Today,FechaVencimiento=DateTime.Today.AddMonths(3)});}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GarantiaInputModel m){if(!ModelState.IsValid){await LoadOrders(m.OrdenTrabajoId);return View(m);}var order=await context.OrdenesTrabajo.Include(o=>o.Garantias).FirstOrDefaultAsync(o=>o.Id==m.OrdenTrabajoId);if(order is null){await LoadOrders(m.OrdenTrabajoId);ModelState.AddModelError(nameof(m.OrdenTrabajoId),"Orden no encontrada.");return View(m);}if(order.Estado is not EstadoOrden.Reparada and not EstadoOrden.Entregada and not EstadoOrden.Cerrada){ModelState.AddModelError("","Solo las reparaciones completadas pueden tener garantía.");await LoadOrders(m.OrdenTrabajoId);return View(m);}if(order.Garantias.Any()){ModelState.AddModelError("","La orden ya tiene una garantía registrada.");await LoadOrders(m.OrdenTrabajoId);return View(m);}if(m.FechaVencimiento.Date<=m.FechaInicio.Date){ModelState.AddModelError(nameof(m.FechaVencimiento),"La fecha de vencimiento debe ser posterior al inicio.");await LoadOrders(m.OrdenTrabajoId);return View(m);}context.Garantias.Add(new Garantia{OrdenTrabajoId=order.Id,FechaInicio=m.FechaInicio.Date,FechaVencimiento=m.FechaVencimiento.Date,Condiciones=m.Condiciones.Trim(),Estado=m.FechaVencimiento.Date>=DateTime.Today?EstadoGarantia.Activa:EstadoGarantia.Vencida});await context.SaveChangesAsync();TempData["Success"]="Garantía registrada.";return RedirectToAction(nameof(Index));}
    public async Task<IActionResult> Details(int id){var g=await context.Garantias.Include(x=>x.OrdenTrabajo).ThenInclude(o=>o.Equipo).ThenInclude(e=>e.Cliente).Include(x=>x.OrdenTrabajo).ThenInclude(o=>o.Equipo).ThenInclude(e=>e.Marca).AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id);return g is null?NotFound():View(g);} 
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Anular(int id){var g=await context.Garantias.FindAsync(id);if(g is null)return NotFound();g.Estado=EstadoGarantia.Anulada;await context.SaveChangesAsync();TempData["Success"]="Garantía anulada.";return RedirectToAction(nameof(Index));}
    private async Task LoadOrders(int? selected){var orders=await context.OrdenesTrabajo.Include(o=>o.Equipo).Where(o=>o.Garantias.Count==0&&(o.Estado==EstadoOrden.Reparada||o.Estado==EstadoOrden.Entregada||o.Estado==EstadoOrden.Cerrada)).OrderByDescending(o=>o.FechaRecepcion).AsNoTracking().ToListAsync();ViewBag.Ordenes=new SelectList(orders,"Id","NumeroOrden",selected);}
}
