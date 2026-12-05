using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RepairFlow.Web.Data;
using RepairFlow.Web.Models;
using RepairFlow.Web.Models.ViewModels;

namespace RepairFlow.Web.Controllers;

[Authorize(Roles="Administrador,Recepcionista")]
public class TecnicosController(ApplicationDbContext context,UserManager<IdentityUser> userManager):Controller
{
    public async Task<IActionResult> Index(string? search,bool? activo){var q=context.Tecnicos.Include(x=>x.Usuario).AsQueryable();if(!string.IsNullOrWhiteSpace(search))q=q.Where(x=>x.Nombre.Contains(search)||x.Apellido.Contains(search)||x.Correo.Contains(search)||x.Especialidad.Contains(search));if(activo.HasValue)q=q.Where(x=>x.Activo==activo.Value);ViewBag.Search=search;ViewBag.Activo=activo;return View(await q.OrderBy(x=>x.Apellido).AsNoTracking().ToListAsync());}
    public async Task<IActionResult> Create(){await LoadUsers();return View(new TecnicoInputModel{Activo=true});}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TecnicoInputModel m){if(!ModelState.IsValid){await LoadUsers();return View(m);}if(await context.Tecnicos.AnyAsync(x=>x.UsuarioId==m.UsuarioId||x.Correo==m.Correo)){ModelState.AddModelError("","El usuario o correo ya está asociado a un técnico.");await LoadUsers();return View(m);}context.Tecnicos.Add(new Tecnico{UsuarioId=m.UsuarioId,Nombre=m.Nombre.Trim(),Apellido=m.Apellido.Trim(),Especialidad=m.Especialidad.Trim(),Telefono=m.Telefono?.Trim(),Correo=m.Correo.Trim(),Activo=m.Activo});await context.SaveChangesAsync();TempData["Success"]="Técnico creado.";return RedirectToAction(nameof(Index));}
    public async Task<IActionResult> Edit(int id){var x=await context.Tecnicos.FindAsync(id);if(x is null)return NotFound();await LoadUsers();return View(new TecnicoInputModel{Id=x.Id,UsuarioId=x.UsuarioId,Nombre=x.Nombre,Apellido=x.Apellido,Especialidad=x.Especialidad,Telefono=x.Telefono,Correo=x.Correo,Activo=x.Activo});}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TecnicoInputModel m){if(!ModelState.IsValid){await LoadUsers();return View(m);}var x=await context.Tecnicos.FindAsync(m.Id);if(x is null)return NotFound();if(await context.Tecnicos.AnyAsync(y=>y.Id!=m.Id&&(y.UsuarioId==m.UsuarioId||y.Correo==m.Correo))){ModelState.AddModelError("","El usuario o correo ya está asociado a otro técnico.");await LoadUsers();return View(m);}x.UsuarioId=m.UsuarioId;x.Nombre=m.Nombre.Trim();x.Apellido=m.Apellido.Trim();x.Especialidad=m.Especialidad.Trim();x.Telefono=m.Telefono?.Trim();x.Correo=m.Correo.Trim();x.Activo=m.Activo;await context.SaveChangesAsync();TempData["Success"]="Técnico actualizado.";return RedirectToAction(nameof(Index));}
    public async Task<IActionResult> Details(int id){var x=await context.Tecnicos.Include(y=>y.Usuario).Include(y=>y.OrdenesTrabajo).AsNoTracking().FirstOrDefaultAsync(y=>y.Id==id);return x is null?NotFound():View(x);}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id){var x=await context.Tecnicos.Include(y=>y.OrdenesTrabajo).FirstOrDefaultAsync(y=>y.Id==id);if(x is null)return NotFound();if(x.OrdenesTrabajo.Any()){x.Activo=false;await context.SaveChangesAsync();TempData["Success"]="El técnico tiene órdenes y fue desactivado.";}else{context.Tecnicos.Remove(x);await context.SaveChangesAsync();TempData["Success"]="Técnico eliminado.";}return RedirectToAction(nameof(Index));}
    private async Task LoadUsers(){var users=await userManager.Users.OrderBy(x=>x.Email).AsNoTracking().ToListAsync();ViewBag.Usuarios=new SelectList(users,"Id","Email");}
}
