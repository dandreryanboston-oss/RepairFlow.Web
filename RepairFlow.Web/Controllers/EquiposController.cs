using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RepairFlow.Web.Data;
using RepairFlow.Web.Models;
using RepairFlow.Web.Models.ViewModels;

namespace RepairFlow.Web.Controllers;

[Authorize(Roles="Administrador,Recepcionista")]
public class EquiposController(ApplicationDbContext context):Controller
{
    public async Task<IActionResult> Index(string? search,int? clienteId,int? marcaId){var q=context.Equipos.Include(x=>x.Cliente).Include(x=>x.Marca).AsQueryable();if(!string.IsNullOrWhiteSpace(search))q=q.Where(x=>x.Modelo.Contains(search)||x.TipoEquipo.Contains(search)||(x.NumeroSerie!=null&&x.NumeroSerie.Contains(search)));if(clienteId.HasValue)q=q.Where(x=>x.ClienteId==clienteId);if(marcaId.HasValue)q=q.Where(x=>x.MarcaId==marcaId);await LoadFilters(clienteId,marcaId);ViewBag.Search=search;return View(await q.OrderBy(x=>x.FechaRegistro).AsNoTracking().ToListAsync());}
    public async Task<IActionResult> Create(){await LoadDropdowns();return View(new EquipoInputModel());}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EquipoInputModel m){if(!ModelState.IsValid){await LoadDropdowns();return View(m);}if(!await context.Clientes.AnyAsync(x=>x.Id==m.ClienteId)||!await context.Marcas.AnyAsync(x=>x.Id==m.MarcaId)){ModelState.AddModelError("", "Cliente o marca no válidos.");await LoadDropdowns();return View(m);}if(!string.IsNullOrWhiteSpace(m.NumeroSerie)&&await context.Equipos.AnyAsync(x=>x.NumeroSerie==m.NumeroSerie)){ModelState.AddModelError(nameof(m.NumeroSerie),"El número de serie ya existe.");await LoadDropdowns();return View(m);}context.Equipos.Add(new Equipo{ClienteId=m.ClienteId,MarcaId=m.MarcaId,TipoEquipo=m.TipoEquipo.Trim(),Modelo=m.Modelo.Trim(),NumeroSerie=m.NumeroSerie?.Trim(),Descripcion=m.Descripcion?.Trim(),FechaRegistro=DateTime.UtcNow});await context.SaveChangesAsync();TempData["Success"]="Equipo registrado.";return RedirectToAction(nameof(Index));}
    public async Task<IActionResult> Edit(int id){var x=await context.Equipos.FindAsync(id);if(x is null)return NotFound();await LoadDropdowns();return View(new EquipoInputModel{Id=x.Id,ClienteId=x.ClienteId,MarcaId=x.MarcaId,TipoEquipo=x.TipoEquipo,Modelo=x.Modelo,NumeroSerie=x.NumeroSerie,Descripcion=x.Descripcion});}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EquipoInputModel m){if(!ModelState.IsValid){await LoadDropdowns();return View(m);}var x=await context.Equipos.FindAsync(m.Id);if(x is null)return NotFound();if(!await context.Clientes.AnyAsync(y=>y.Id==m.ClienteId)||!await context.Marcas.AnyAsync(y=>y.Id==m.MarcaId)){ModelState.AddModelError("","Cliente o marca no válidos.");await LoadDropdowns();return View(m);}if(!string.IsNullOrWhiteSpace(m.NumeroSerie)&&await context.Equipos.AnyAsync(y=>y.Id!=m.Id&&y.NumeroSerie==m.NumeroSerie)){ModelState.AddModelError(nameof(m.NumeroSerie),"El número de serie ya existe.");await LoadDropdowns();return View(m);}x.ClienteId=m.ClienteId;x.MarcaId=m.MarcaId;x.TipoEquipo=m.TipoEquipo.Trim();x.Modelo=m.Modelo.Trim();x.NumeroSerie=m.NumeroSerie?.Trim();x.Descripcion=m.Descripcion?.Trim();await context.SaveChangesAsync();TempData["Success"]="Equipo actualizado.";return RedirectToAction(nameof(Index));}
    public async Task<IActionResult> Details(int id){var x=await context.Equipos.Include(y=>y.Cliente).Include(y=>y.Marca).Include(y=>y.OrdenesTrabajo).AsNoTracking().FirstOrDefaultAsync(y=>y.Id==id);return x is null?NotFound():View(x);}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id){var x=await context.Equipos.Include(y=>y.OrdenesTrabajo).FirstOrDefaultAsync(y=>y.Id==id);if(x is null)return NotFound();if(x.OrdenesTrabajo.Any()){TempData["Error"]="No puede eliminarse: tiene órdenes de trabajo asociadas.";}else{context.Equipos.Remove(x);await context.SaveChangesAsync();TempData["Success"]="Equipo eliminado.";}return RedirectToAction(nameof(Index));}
    private async Task LoadDropdowns(){ViewBag.Clientes=new SelectList(await context.Clientes.Where(x=>x.Activo).OrderBy(x=>x.Apellido).AsNoTracking().ToListAsync(),"Id","NumeroDocumento");ViewBag.Marcas=new SelectList(await context.Marcas.OrderBy(x=>x.Nombre).AsNoTracking().ToListAsync(),"Id","Nombre");}
    private async Task LoadFilters(int? clienteId,int? marcaId){ViewBag.Clientes=new SelectList(await context.Clientes.OrderBy(x=>x.Apellido).AsNoTracking().ToListAsync(),"Id","NumeroDocumento",clienteId);ViewBag.Marcas=new SelectList(await context.Marcas.OrderBy(x=>x.Nombre).AsNoTracking().ToListAsync(),"Id","Nombre",marcaId);}
}
