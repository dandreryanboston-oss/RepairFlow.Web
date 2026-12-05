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
public class FacturasController(ApplicationDbContext context,IConfiguration configuration):Controller
{
    public async Task<IActionResult> Index(string? search,EstadoFactura? estado)
    {var q=context.Facturas.Include(f=>f.OrdenTrabajo).ThenInclude(o=>o.Equipo).ThenInclude(e=>e.Cliente).Include(f=>f.Pagos).AsQueryable();if(!string.IsNullOrWhiteSpace(search))q=q.Where(f=>f.NumeroFactura.Contains(search)||f.OrdenTrabajo.NumeroOrden.Contains(search)||f.OrdenTrabajo.Equipo.Cliente.Nombre.Contains(search)||f.OrdenTrabajo.Equipo.Cliente.Apellido.Contains(search));if(estado.HasValue)q=q.Where(f=>f.Estado==estado.Value);ViewBag.Search=search;ViewBag.Estados=new SelectList(Enum.GetValues<EstadoFactura>(),estado);return View(await q.OrderByDescending(f=>f.FechaEmision).AsNoTracking().ToListAsync());}

    public async Task<IActionResult> Generar(int? ordenTrabajoId)
    {var eligible=context.OrdenesTrabajo.Include(o=>o.Equipo).ThenInclude(e=>e.Cliente).Include(o=>o.DetallesServicio).Include(o=>o.DetallesMaterial).Include(o=>o.Factura).Where(o=>o.Factura==null&&(o.Estado==EstadoOrden.Reparada||o.Estado==EstadoOrden.Entregada||o.Estado==EstadoOrden.Cerrada));if(ordenTrabajoId.HasValue)eligible=eligible.Where(o=>o.Id==ordenTrabajoId.Value);ViewBag.Ordenes=new SelectList(await eligible.OrderByDescending(o=>o.FechaRecepcion).AsNoTracking().ToListAsync(),"Id","NumeroOrden",ordenTrabajoId);return View(new FacturaInputModel{OrdenTrabajoId=ordenTrabajoId??0});}

    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Generar(FacturaInputModel m)
    {if(!ModelState.IsValid){return await Generar(m.OrdenTrabajoId);}var order=await context.OrdenesTrabajo.Include(o=>o.DetallesServicio).Include(o=>o.DetallesMaterial).Include(o=>o.Factura).FirstOrDefaultAsync(o=>o.Id==m.OrdenTrabajoId);if(order is null)return NotFound();if(order.Factura is not null){TempData["Error"]="La orden ya tiene una factura.";return RedirectToAction(nameof(Index));}if(order.Estado is not EstadoOrden.Reparada and not EstadoOrden.Entregada and not EstadoOrden.Cerrada){TempData["Error"]="Solo se puede facturar una reparación completada.";return RedirectToAction(nameof(Generar));}
        var subtotal=order.DetallesServicio.Sum(d=>Round(d.PrecioUnitario*d.Cantidad))+order.DetallesMaterial.Sum(d=>Round(d.PrecioUnitario*d.Cantidad));if(subtotal<=0){TempData["Error"]="La orden no tiene servicios ni materiales facturables.";return RedirectToAction(nameof(Generar));}var descuento=Round(m.Descuento);if(descuento<0||descuento>subtotal){TempData["Error"]="El descuento no es válido.";return RedirectToAction(nameof(Generar));}
        var taxRate=configuration.GetValue<decimal>("Billing:TaxRate",0.19m);var net=subtotal-descuento;var tax=Round(net*taxRate);var total=Round(net+tax);
        await using var tx=await context.Database.BeginTransactionAsync();var year=DateTime.Now.Year;var count=await context.Facturas.CountAsync(f=>f.NumeroFactura.StartsWith($"FAC-{year}-"));string number;do{count++;number=$"FAC-{year}-{count:D6}";}while(await context.Facturas.AnyAsync(f=>f.NumeroFactura==number));var factura=new Factura{NumeroFactura=number,OrdenTrabajoId=order.Id,FechaEmision=DateTime.UtcNow,Subtotal=subtotal,Descuento=descuento,Impuesto=tax,Total=total,Estado=EstadoFactura.Pendiente};context.Facturas.Add(factura);await context.SaveChangesAsync();await tx.CommitAsync();TempData["Success"]=$"Factura {number} generada por COP {total:N0}.";return RedirectToAction(nameof(Details),new{id=factura.Id});}

    public async Task<IActionResult> Details(int id){var f=await context.Facturas.Include(x=>x.OrdenTrabajo).ThenInclude(o=>o.Equipo).ThenInclude(e=>e.Cliente).Include(x=>x.OrdenTrabajo).ThenInclude(o=>o.Equipo).ThenInclude(e=>e.Marca).Include(x=>x.OrdenTrabajo).ThenInclude(o=>o.DetallesServicio).ThenInclude(d=>d.Servicio).Include(x=>x.OrdenTrabajo).ThenInclude(o=>o.DetallesMaterial).ThenInclude(d=>d.Material).Include(x=>x.Pagos).AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id);if(f is null)return NotFound();ViewBag.Pagado=f.Pagos.Sum(p=>p.Monto);ViewBag.Saldo=f.Total-ViewBag.Pagado;return View(f);}

    public async Task<IActionResult> Imprimir(int id){var f=await context.Facturas.Include(x=>x.OrdenTrabajo).ThenInclude(o=>o.Equipo).ThenInclude(e=>e.Cliente).Include(x=>x.OrdenTrabajo).ThenInclude(o=>o.Equipo).ThenInclude(e=>e.Marca).Include(x=>x.OrdenTrabajo).ThenInclude(o=>o.DetallesServicio).ThenInclude(d=>d.Servicio).Include(x=>x.OrdenTrabajo).ThenInclude(o=>o.DetallesMaterial).ThenInclude(d=>d.Material).Include(x=>x.Pagos).AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id);if(f is null)return NotFound();ViewBag.Pagado=f.Pagos.Sum(p=>p.Monto);ViewBag.Saldo=f.Total-ViewBag.Pagado;return View(f);}
    private static decimal Round(decimal value)=>decimal.Round(value,2,MidpointRounding.AwayFromZero);
}
