using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairFlow.Web.Data;
using RepairFlow.Web.Models;
using RepairFlow.Web.Models.ViewModels;

namespace RepairFlow.Web.Controllers;

[Authorize(Roles="Administrador,Recepcionista")]
public class MaterialesController(ApplicationDbContext context):Controller
{
    public async Task<IActionResult> Index(string? search,bool? activo,bool bajoStock=false){var q=context.Materiales.AsQueryable();if(!string.IsNullOrWhiteSpace(search))q=q.Where(x=>x.Nombre.Contains(search)||x.Codigo.Contains(search));if(activo.HasValue)q=q.Where(x=>x.Activo==activo.Value);if(bajoStock)q=q.Where(x=>x.Stock<=x.StockMinimo);ViewBag.Search=search;ViewBag.Activo=activo;ViewBag.BajoStock=bajoStock;return View(await q.OrderBy(x=>x.Nombre).AsNoTracking().ToListAsync());}
    public IActionResult Create()=>View(new MaterialInputModel{Activo=true,Stock=0,StockMinimo=0});
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MaterialInputModel m){if(!ModelState.IsValid)return View(m);if(await context.Materiales.AnyAsync(x=>x.Codigo==m.Codigo.Trim())){ModelState.AddModelError(nameof(m.Codigo),"Ya existe un material con ese código.");return View(m);}context.Materiales.Add(new Material{Codigo=m.Codigo.Trim(),Nombre=m.Nombre.Trim(),Descripcion=m.Descripcion?.Trim(),Stock=m.Stock,StockMinimo=m.StockMinimo,CostoUnitario=Round(m.CostoUnitario),PrecioVenta=Round(m.PrecioVenta),Activo=m.Activo});await context.SaveChangesAsync();TempData["Success"]="Material creado.";return RedirectToAction(nameof(Index));}
    public async Task<IActionResult> Edit(int id){var x=await context.Materiales.FindAsync(id);if(x is null)return NotFound();return View(new MaterialInputModel{Id=x.Id,Codigo=x.Codigo,Nombre=x.Nombre,Descripcion=x.Descripcion,Stock=x.Stock,StockMinimo=x.StockMinimo,CostoUnitario=x.CostoUnitario,PrecioVenta=x.PrecioVenta,Activo=x.Activo});}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(MaterialInputModel m){if(!ModelState.IsValid)return View(m);var x=await context.Materiales.FindAsync(m.Id);if(x is null)return NotFound();if(await context.Materiales.AnyAsync(y=>y.Id!=m.Id&&y.Codigo==m.Codigo.Trim())){ModelState.AddModelError(nameof(m.Codigo),"Ya existe otro material con ese código.");return View(m);}x.Codigo=m.Codigo.Trim();x.Nombre=m.Nombre.Trim();x.Descripcion=m.Descripcion?.Trim();x.Stock=m.Stock;x.StockMinimo=m.StockMinimo;x.CostoUnitario=Round(m.CostoUnitario);x.PrecioVenta=Round(m.PrecioVenta);x.Activo=m.Activo;await context.SaveChangesAsync();TempData["Success"]="Material actualizado.";return RedirectToAction(nameof(Index));}
    public async Task<IActionResult> Details(int id){var x=await context.Materiales.Include(y=>y.DetallesMaterial).AsNoTracking().FirstOrDefaultAsync(y=>y.Id==id);return x is null?NotFound():View(x);}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id){var x=await context.Materiales.Include(y=>y.DetallesMaterial).FirstOrDefaultAsync(y=>y.Id==id);if(x is null)return NotFound();if(x.DetallesMaterial.Any()){x.Activo=false;await context.SaveChangesAsync();TempData["Success"]="El material tiene historial y fue desactivado.";}else{context.Materiales.Remove(x);await context.SaveChangesAsync();TempData["Success"]="Material eliminado.";}return RedirectToAction(nameof(Index));}
    private static decimal Round(decimal value)=>decimal.Round(value,2,MidpointRounding.AwayFromZero);
}
