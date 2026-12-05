using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairFlow.Web.Data;
using RepairFlow.Web.Models;
using RepairFlow.Web.Models.ViewModels;

namespace RepairFlow.Web.Controllers;

[Authorize(Roles="Administrador,Recepcionista")]
public class ServiciosController(ApplicationDbContext context):Controller
{
    public async Task<IActionResult> Index(string? search,bool? activo){var q=context.Servicios.AsQueryable();if(!string.IsNullOrWhiteSpace(search))q=q.Where(x=>x.Nombre.Contains(search)|| (x.Descripcion!=null&&x.Descripcion.Contains(search)));if(activo.HasValue)q=q.Where(x=>x.Activo==activo);ViewBag.Search=search;ViewBag.Activo=activo;return View(await q.OrderBy(x=>x.Nombre).AsNoTracking().ToListAsync());}
    public IActionResult Create()=>View(new ServicioInputModel{Activo=true});
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ServicioInputModel m){if(!ModelState.IsValid)return View(m);if(await context.Servicios.AnyAsync(x=>x.Nombre==m.Nombre.Trim())){ModelState.AddModelError(nameof(m.Nombre),"Ya existe un servicio con ese nombre.");return View(m);}context.Servicios.Add(new Servicio{Nombre=m.Nombre.Trim(),Descripcion=m.Descripcion?.Trim(),Precio=Round(m.Precio),Costo=Round(m.Costo),Activo=m.Activo});await context.SaveChangesAsync();TempData["Success"]="Servicio creado.";return RedirectToAction(nameof(Index));}
    public async Task<IActionResult> Edit(int id){var x=await context.Servicios.FindAsync(id);if(x is null)return NotFound();return View(new ServicioInputModel{Id=x.Id,Nombre=x.Nombre,Descripcion=x.Descripcion,Precio=x.Precio,Costo=x.Costo,Activo=x.Activo});}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ServicioInputModel m){if(!ModelState.IsValid)return View(m);var x=await context.Servicios.FindAsync(m.Id);if(x is null)return NotFound();if(await context.Servicios.AnyAsync(y=>y.Id!=m.Id&&y.Nombre==m.Nombre.Trim())){ModelState.AddModelError(nameof(m.Nombre),"Ya existe otro servicio con ese nombre.");return View(m);}x.Nombre=m.Nombre.Trim();x.Descripcion=m.Descripcion?.Trim();x.Precio=Round(m.Precio);x.Costo=Round(m.Costo);x.Activo=m.Activo;await context.SaveChangesAsync();TempData["Success"]="Servicio actualizado.";return RedirectToAction(nameof(Index));}
    public async Task<IActionResult> Details(int id){var x=await context.Servicios.Include(y=>y.DetallesServicio).AsNoTracking().FirstOrDefaultAsync(y=>y.Id==id);return x is null?NotFound():View(x);}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id){var x=await context.Servicios.Include(y=>y.DetallesServicio).FirstOrDefaultAsync(y=>y.Id==id);if(x is null)return NotFound();if(x.DetallesServicio.Any()){x.Activo=false;await context.SaveChangesAsync();TempData["Success"]="El servicio tiene historial y fue desactivado.";}else{context.Servicios.Remove(x);await context.SaveChangesAsync();TempData["Success"]="Servicio eliminado.";}return RedirectToAction(nameof(Index));}
    private static decimal Round(decimal value)=>decimal.Round(value,2,MidpointRounding.AwayFromZero);
}
