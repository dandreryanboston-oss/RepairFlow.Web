using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairFlow.Web.Data;

namespace RepairFlow.Web.Controllers;

[Authorize]
public class SeguimientosController(ApplicationDbContext context):Controller
{
    public async Task<IActionResult> Index(string? search){var q=context.Seguimientos.Include(s=>s.OrdenTrabajo).ThenInclude(o=>o.Equipo).ThenInclude(e=>e.Cliente).Include(s=>s.Usuario).AsQueryable();if(User.IsInRole("Tecnico")&&!User.IsInRole("Administrador")&&!User.IsInRole("Recepcionista")){var userId=User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;q=q.Where(s=>s.UsuarioId==userId);}if(!string.IsNullOrWhiteSpace(search))q=q.Where(s=>s.OrdenTrabajo.NumeroOrden.Contains(search)||s.Comentario!=null&&s.Comentario.Contains(search)||s.OrdenTrabajo.Equipo.Cliente.Nombre.Contains(search)||s.OrdenTrabajo.Equipo.Cliente.Apellido.Contains(search));ViewBag.Search=search;return View(await q.OrderByDescending(s=>s.Fecha).AsNoTracking().ToListAsync());}
    public async Task<IActionResult> Details(int id){var s=await context.Seguimientos.Include(x=>x.OrdenTrabajo).ThenInclude(o=>o.Equipo).ThenInclude(e=>e.Cliente).Include(x=>x.Usuario).AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id);if(s is null)return NotFound();if(User.IsInRole("Tecnico")&&!User.IsInRole("Administrador")&&!User.IsInRole("Recepcionista")&&s.UsuarioId!=User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value)return Forbid();return View(s);}
}
