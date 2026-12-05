using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairFlow.Web.Data;
using RepairFlow.Web.Models;
using RepairFlow.Web.Models.ViewModels;

namespace RepairFlow.Web.Controllers;

[Authorize(Roles="Administrador,Recepcionista")]
public class MarcasController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        var q=context.Marcas.AsQueryable();
        if(!string.IsNullOrWhiteSpace(search)) q=q.Where(x=>x.Nombre.Contains(search));
        ViewBag.Search=search;
        return View(await q.OrderBy(x=>x.Nombre).AsNoTracking().ToListAsync());
    }
    public IActionResult Create()=>View(new MarcaInputModel());
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MarcaInputModel m)
    {
        if(!ModelState.IsValid)return View(m);
        if(await context.Marcas.AnyAsync(x=>x.Nombre==m.Nombre.Trim())){ModelState.AddModelError(nameof(m.Nombre),"La marca ya existe.");return View(m);}
        context.Marcas.Add(new Marca{Nombre=m.Nombre.Trim(),Descripcion=m.Descripcion?.Trim()});await context.SaveChangesAsync();
        TempData["Success"]="Marca creada correctamente.";return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id){var x=await context.Marcas.FindAsync(id);if(x is null)return NotFound();return View(new MarcaInputModel{Id=x.Id,Nombre=x.Nombre,Descripcion=x.Descripcion});}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(MarcaInputModel m)
    {if(!ModelState.IsValid)return View(m);var x=await context.Marcas.FindAsync(m.Id);if(x is null)return NotFound();if(await context.Marcas.AnyAsync(y=>y.Id!=m.Id&&y.Nombre==m.Nombre.Trim())){ModelState.AddModelError(nameof(m.Nombre),"Ya existe otra marca con ese nombre.");return View(m);}x.Nombre=m.Nombre.Trim();x.Descripcion=m.Descripcion?.Trim();await context.SaveChangesAsync();TempData["Success"]="Marca actualizada.";return RedirectToAction(nameof(Index));}
    public async Task<IActionResult> Details(int id){var x=await context.Marcas.Include(y=>y.Equipos).AsNoTracking().FirstOrDefaultAsync(y=>y.Id==id);return x is null?NotFound():View(x);}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id){var x=await context.Marcas.Include(y=>y.Equipos).FirstOrDefaultAsync(y=>y.Id==id);if(x is null)return NotFound();if(x.Equipos.Any()){TempData["Error"]="No puede eliminarse: tiene equipos asociados.";}else{context.Marcas.Remove(x);await context.SaveChangesAsync();TempData["Success"]="Marca eliminada.";}return RedirectToAction(nameof(Index));}
}
