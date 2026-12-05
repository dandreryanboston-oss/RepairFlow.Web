using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairFlow.Web.Data;
using RepairFlow.Web.Models;
using RepairFlow.Web.Models.ViewModels;

namespace RepairFlow.Web.Controllers;

[Authorize(Roles = "Administrador,Recepcionista")]
public class ClientesController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        var query = context.Clientes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(c => c.Nombre.Contains(search) || c.Apellido.Contains(search) || c.NumeroDocumento.Contains(search) || c.Correo.Contains(search));
        }
        ViewBag.Search = search;
        return View(await query.OrderBy(c => c.Apellido).ThenBy(c => c.Nombre).AsNoTracking().ToListAsync());
    }

    public IActionResult Create() => View(new ClienteInputModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClienteInputModel model)
    {
        if (!ModelState.IsValid) return View(model);
        if (await context.Clientes.AnyAsync(c => c.TipoDocumento == model.TipoDocumento && c.NumeroDocumento == model.NumeroDocumento))
        {
            ModelState.AddModelError(nameof(model.NumeroDocumento), "Ya existe un cliente con este documento.");
            return View(model);
        }
        context.Clientes.Add(new Cliente
        {
            Nombre = model.Nombre.Trim(), Apellido = model.Apellido.Trim(), TipoDocumento = model.TipoDocumento.Trim(),
            NumeroDocumento = model.NumeroDocumento.Trim(), Telefono = model.Telefono.Trim(), Correo = model.Correo.Trim(),
            Direccion = model.Direccion.Trim(), Activo = model.Activo, FechaRegistro = DateTime.UtcNow
        });
        await context.SaveChangesAsync();
        TempData["Success"] = "Cliente creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var c = await context.Clientes.FindAsync(id);
        if (c is null) return NotFound();
        return View(new ClienteInputModel
        {
            Id = c.Id, Nombre = c.Nombre, Apellido = c.Apellido, TipoDocumento = c.TipoDocumento,
            NumeroDocumento = c.NumeroDocumento, Telefono = c.Telefono, Correo = c.Correo,
            Direccion = c.Direccion, Activo = c.Activo
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ClienteInputModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var c = await context.Clientes.FindAsync(model.Id);
        if (c is null) return NotFound();
        if (await context.Clientes.AnyAsync(x => x.Id != c.Id && x.TipoDocumento == model.TipoDocumento && x.NumeroDocumento == model.NumeroDocumento))
        {
            ModelState.AddModelError(nameof(model.NumeroDocumento), "Ya existe otro cliente con este documento.");
            return View(model);
        }
        c.Nombre = model.Nombre.Trim(); c.Apellido = model.Apellido.Trim(); c.TipoDocumento = model.TipoDocumento.Trim();
        c.NumeroDocumento = model.NumeroDocumento.Trim(); c.Telefono = model.Telefono.Trim(); c.Correo = model.Correo.Trim();
        c.Direccion = model.Direccion.Trim(); c.Activo = model.Activo;
        await context.SaveChangesAsync();
        TempData["Success"] = "Cliente actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var c = await context.Clientes.Include(x => x.Equipos).ThenInclude(e => e.Marca)
            .AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return c is null ? NotFound() : View(c);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await context.Clientes.Include(x => x.Equipos).FirstOrDefaultAsync(x => x.Id == id);
        if (c is null) return NotFound();
        if (c.Equipos.Count > 0)
        {
            c.Activo = false; await context.SaveChangesAsync();
            TempData["Success"] = "El cliente tiene equipos asociados y fue desactivado.";
        }
        else
        {
            context.Clientes.Remove(c); await context.SaveChangesAsync();
            TempData["Success"] = "Cliente eliminado correctamente.";
        }
        return RedirectToAction(nameof(Index));
    }
}
