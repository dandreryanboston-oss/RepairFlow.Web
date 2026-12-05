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
public class PagosController(ApplicationDbContext context):Controller
{
    public async Task<IActionResult> Index(string? search,MetodoPago? metodo){var q=context.Pagos.Include(p=>p.Factura).ThenInclude(f=>f.OrdenTrabajo).ThenInclude(o=>o.Equipo).ThenInclude(e=>e.Cliente).AsQueryable();if(!string.IsNullOrWhiteSpace(search))q=q.Where(p=>p.Factura.NumeroFactura.Contains(search)||(p.Referencia!=null&&p.Referencia.Contains(search))||p.Factura.OrdenTrabajo.Equipo.Cliente.Nombre.Contains(search)||p.Factura.OrdenTrabajo.Equipo.Cliente.Apellido.Contains(search));if(metodo.HasValue)q=q.Where(p=>p.MetodoPago==metodo.Value);ViewBag.Search=search;ViewBag.Metodos=new SelectList(Enum.GetValues<MetodoPago>(),metodo);return View(await q.OrderByDescending(p=>p.FechaPago).AsNoTracking().ToListAsync());}
    public async Task<IActionResult> Create(int? facturaId){await LoadFacturas(facturaId);var model=new PagoInputModel{FacturaId=facturaId??0};if(facturaId.HasValue){var f=await context.Facturas.Include(x=>x.Pagos).AsNoTracking().FirstOrDefaultAsync(x=>x.Id==facturaId);if(f is not null)ViewBag.SaldoPendiente=f.Total-f.Pagos.Sum(p=>p.Monto);}return View(model);}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PagoInputModel m){if(!ModelState.IsValid){await LoadFacturas(m.FacturaId);return View(m);}var factura=await context.Facturas.Include(f=>f.Pagos).FirstOrDefaultAsync(f=>f.Id==m.FacturaId);if(factura is null){await LoadFacturas(m.FacturaId);ModelState.AddModelError(nameof(m.FacturaId),"Factura no encontrada.");return View(m);}if(factura.Estado==EstadoFactura.Anulada){ModelState.AddModelError("","No se permiten pagos sobre facturas anuladas.");await LoadFacturas(m.FacturaId);return View(m);}var paid=factura.Pagos.Sum(p=>p.Monto);var balance=factura.Total-paid;var amount=Round(m.Monto);if(amount<=0||amount>balance){ModelState.AddModelError(nameof(m.Monto),$"El pago debe ser positivo y no superar el saldo de COP {balance:N0}.");ViewBag.SaldoPendiente=balance;await LoadFacturas(m.FacturaId);return View(m);}await using var tx=await context.Database.BeginTransactionAsync();context.Pagos.Add(new Pago{FacturaId=factura.Id,FechaPago=DateTime.UtcNow,Monto=amount,MetodoPago=m.MetodoPago,Referencia=m.Referencia?.Trim(),Observaciones=m.Observaciones?.Trim()});paid+=amount;if(paid>=factura.Total)factura.Estado=EstadoFactura.Pagada;else if(paid>0)factura.Estado=EstadoFactura.PagadaParcialmente;await context.SaveChangesAsync();await tx.CommitAsync();TempData["Success"]=$"Pago de COP {amount:N0} registrado.";return RedirectToAction("Details","Facturas",new{id=factura.Id});}
    public async Task<IActionResult> Details(int id){var p=await context.Pagos.Include(x=>x.Factura).ThenInclude(f=>f.OrdenTrabajo).ThenInclude(o=>o.Equipo).ThenInclude(e=>e.Cliente).AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id);return p is null?NotFound():View(p);}
    private async Task LoadFacturas(int? selected){var list=await context.Facturas.Include(f=>f.Pagos).Include(f=>f.OrdenTrabajo).Where(f=>f.Estado!=EstadoFactura.Anulada&&f.Estado!=EstadoFactura.Pagada).OrderByDescending(f=>f.FechaEmision).AsNoTracking().ToListAsync();var items=list.Select(f=>new{f.Id,Texto=$"{f.NumeroFactura} - saldo COP {f.Total-f.Pagos.Sum(p=>p.Monto):N0}"}).ToList();ViewBag.Facturas=new SelectList(items,"Id","Texto",selected);}
    private static decimal Round(decimal value)=>decimal.Round(value,2,MidpointRounding.AwayFromZero);
}
