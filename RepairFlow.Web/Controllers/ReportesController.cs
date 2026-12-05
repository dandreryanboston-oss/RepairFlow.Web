using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RepairFlow.Web.Models.ViewModels;
using RepairFlow.Web.Services;

namespace RepairFlow.Web.Controllers;

[Authorize(Roles = "Administrador,Recepcionista")]
public class ReportesController(ReportesService reportes) : Controller
{
    [HttpGet]
    public IActionResult Index() => View();

    [HttpGet] public async Task<IActionResult> OrdenesAbiertas(DateTime? desde, DateTime? hasta) => await Render(async f => await reportes.OrdenesAbiertasAsync(f), desde, hasta, "OrdenesAbiertas");
    [HttpGet] public async Task<IActionResult> OrdenesCerradas(DateTime? desde, DateTime? hasta) => await Render(async f => await reportes.OrdenesCerradasAsync(f), desde, hasta, "OrdenesCerradas");
    [HttpGet] public async Task<IActionResult> OrdenesPorTecnico(DateTime? desde, DateTime? hasta) => await Render(async f => await reportes.OrdenesPorTecnicoAsync(f), desde, hasta, "OrdenesPorTecnico");
    [HttpGet] public async Task<IActionResult> TiempoPromedioReparacion(DateTime? desde, DateTime? hasta) => await Render(async f => await reportes.TiempoPromedioAsync(f), desde, hasta, "TiempoPromedioReparacion");
    [HttpGet] public async Task<IActionResult> EquiposReparados(DateTime? desde, DateTime? hasta) => await Render(async f => await reportes.EquiposReparadosAsync(f), desde, hasta, "EquiposReparados");
    [HttpGet] public async Task<IActionResult> ServiciosMasFrecuentes(DateTime? desde, DateTime? hasta) => await Render(async f => await reportes.ServiciosFrecuentesAsync(f), desde, hasta, "ServiciosMasFrecuentes");

    [Authorize(Roles="Administrador")]
    [HttpGet] public async Task<IActionResult> FacturacionMensual(DateTime? desde, DateTime? hasta) => await Render(async f => await reportes.FacturacionMensualAsync(f), desde, hasta, "FacturacionMensual");

    [HttpGet] public async Task<IActionResult> ClientesRecurrentes(DateTime? desde, DateTime? hasta) => await Render(async f => await reportes.ClientesRecurrentesAsync(f), desde, hasta, "ClientesRecurrentes");

    [Authorize(Roles="Administrador")]
    [HttpGet] public async Task<IActionResult> EficienciaPorTecnico(DateTime? desde, DateTime? hasta) => await Render(async f => await reportes.EficienciaTecnicosAsync(f), desde, hasta, "EficienciaPorTecnico");

    [Authorize(Roles="Administrador")]
    [HttpGet] public async Task<IActionResult> CostosReparacion(DateTime? desde, DateTime? hasta) => await Render(async f => await reportes.CostosReparacionAsync(f), desde, hasta, "CostosReparacion");

    [HttpGet] public async Task<IActionResult> OrdenesEnProceso(DateTime? desde, DateTime? hasta) => await Render(async f => await reportes.OrdenesEnProcesoAsync(f), desde, hasta, "OrdenesEnProceso");
    [HttpGet] public async Task<IActionResult> MaterialesUtilizados(DateTime? desde, DateTime? hasta) => await Render(async f => await reportes.MaterialesUtilizadosAsync(f), desde, hasta, "MaterialesUtilizados");
    [HttpGet] public async Task<IActionResult> GarantiasActivas(DateTime? desde, DateTime? hasta) => await Render(async f => await reportes.GarantiasActivasAsync(f), desde, hasta, "GarantiasActivas");
    [HttpGet] public async Task<IActionResult> EquiposPorMarca(DateTime? desde, DateTime? hasta) => await Render(async f => await reportes.EquiposPorMarcaAsync(f), desde, hasta, "EquiposPorMarca");

    [Authorize(Roles="Administrador")]
    [HttpGet] public async Task<IActionResult> ProductividadMensual(DateTime? desde, DateTime? hasta) => await Render(async f => await reportes.ProductividadMensualAsync(f), desde, hasta, "ProductividadMensual");

    [HttpGet]
    public async Task<IActionResult> Exportar(int id, DateTime? desde, DateTime? hasta)
    {
        if (id is 7 or 9 or 10 or 15 && !User.IsInRole("Administrador")) return Forbid();
        var filter = new ReportFilterModel { Desde=desde, Hasta=hasta };
        try
        {
            var (name, headers, rows) = id switch
            {
                1 => await Csv1(filter),
                2 => await Csv2(filter),
                3 => await Csv3(filter),
                4 => await Csv4(filter),
                5 => await Csv5(filter),
                6 => await Csv6(filter),
                7 => await Csv7(filter),
                8 => await Csv8(filter),
                9 => await Csv9(filter),
                10 => await Csv10(filter),
                11 => await Csv11(filter),
                12 => await Csv12(filter),
                13 => await Csv13(filter),
                14 => await Csv14(filter),
                15 => await Csv15(filter),
                _ => throw new ArgumentOutOfRangeException(nameof(id), "El reporte no existe.")
            };
            var csv = new StringBuilder();
            csv.AppendLine(string.Join(';', headers.Select(SanitizeHeader)));
            foreach (var row in rows) csv.AppendLine(string.Join(';', row.Select(SanitizeCsv)));
            var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
            return File(bytes, "text/csv; charset=utf-8", name);
        }
        catch (ArgumentException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    private async Task<IActionResult> Render<T>(Func<ReportFilterModel, Task<ReportResult<T>>> loader, DateTime? desde, DateTime? hasta, string viewName)
    {
        var filter = new ReportFilterModel { Desde=desde, Hasta=hasta };
        try { return View(viewName, await loader(filter)); }
        catch (ArgumentException ex) { TempData["Error"] = ex.Message; return View(viewName, new ReportResult<T> { Filter=filter, Rows=Array.Empty<T>() }); }
    }

    private static string SanitizeCsv(string value)
    {
        var text=value?.Replace("\r"," ").Replace("\n"," ").Trim() ?? string.Empty;
        if (text.StartsWith("=",StringComparison.Ordinal)||text.StartsWith("+",StringComparison.Ordinal)||text.StartsWith("-",StringComparison.Ordinal)||text.StartsWith("@",StringComparison.Ordinal)) text="'"+text;
        return '"'+text.Replace("\"","\"\"")+'"';
    }
    private static string SanitizeHeader(string value)=>SanitizeCsv(value);

    private static (string,string[],IReadOnlyList<string[]>) CsvRows(string name,string[] headers,IEnumerable<IEnumerable<object?>> source)
        => (name,headers,source.Select(r=>r.Select(v=>v switch{null=>string.Empty,IFormattable f=>f.ToString(null,CultureInfo.GetCultureInfo("es-CO")),_=>v.ToString()??string.Empty}).ToArray()).ToList());

    private async Task<(string,string[],IReadOnlyList<string[]>)> Csv1(ReportFilterModel f){var r=await reportes.OrdenesAbiertasAsync(f);return CsvRows("Reporte01-Ordenes-Abiertas.csv",["Número","Cliente","Equipo","Técnico","Recepción","Estado","Prioridad","Días abiertos"],r.Rows.Select(x=>new object[]{x.NumeroOrden,x.Cliente,x.Equipo,x.Tecnico,x.FechaRecepcion,x.Estado,x.Prioridad,x.DiasAbiertos}));}
    private async Task<(string,string[],IReadOnlyList<string[]>)> Csv2(ReportFilterModel f){var r=await reportes.OrdenesCerradasAsync(f);return CsvRows("Reporte02-Ordenes-Cerradas.csv",["Número","Cliente","Equipo","Técnico","Finalización","Entrega"],r.Rows.Select(x=>new object[]{x.NumeroOrden,x.Cliente,x.Equipo,x.Tecnico,x.FechaFinalizacion,x.FechaEntrega}));}
    private async Task<(string,string[],IReadOnlyList<string[]>)> Csv3(ReportFilterModel f){var r=await reportes.OrdenesPorTecnicoAsync(f);return CsvRows("Reporte03-Ordenes-Por-Tecnico.csv",["Técnico","Total asignadas","En proceso","Reparadas","Cerradas","Canceladas"],r.Rows.Select(x=>new object[]{x.Tecnico,x.TotalAsignadas,x.EnProceso,x.Reparadas,x.Cerradas,x.Canceladas}));}
    private async Task<(string,string[],IReadOnlyList<string[]>)> Csv4(ReportFilterModel f){var r=await reportes.TiempoPromedioAsync(f);return CsvRows("Reporte04-Tiempo-Promedio.csv",["Técnico","Órdenes válidas","Promedio horas"],r.Rows.Select(x=>new object[]{x.Tecnico,x.OrdenesValidas,x.PromedioHoras}));}
    private async Task<(string,string[],IReadOnlyList<string[]>)> Csv5(ReportFilterModel f){var r=await reportes.EquiposReparadosAsync(f);return CsvRows("Reporte05-Equipos-Reparados.csv",["Tipo","Marca","Modelo","Cliente","Serie","Reparaciones"],r.Rows.Select(x=>new object[]{x.TipoEquipo,x.Marca,x.Modelo,x.Cliente,x.NumeroSerie,x.ReparacionesCompletadas}));}
    private async Task<(string,string[],IReadOnlyList<string[]>)> Csv6(ReportFilterModel f){var r=await reportes.ServiciosFrecuentesAsync(f);return CsvRows("Reporte06-Servicios-Frecuentes.csv",["Servicio","Cantidad","Número de órdenes"],r.Rows.Select(x=>new object[]{x.Servicio,x.CantidadTotal,x.NumeroOrdenes}));}
    private async Task<(string,string[],IReadOnlyList<string[]>)> Csv7(ReportFilterModel f){var r=await reportes.FacturacionMensualAsync(f);return CsvRows("Reporte07-Facturacion-Mensual.csv",["Año","Mes","Facturas","Subtotal COP","Descuentos COP","Impuestos COP","Total COP","Pagado COP","Saldo COP"],r.Rows.Select(x=>new object[]{x.Anio,x.Mes,x.CantidadFacturas,x.Subtotal,x.Descuentos,x.Impuestos,x.TotalFacturado,x.TotalPagado,x.SaldoPendiente}));}
    private async Task<(string,string[],IReadOnlyList<string[]>)> Csv8(ReportFilterModel f){var r=await reportes.ClientesRecurrentesAsync(f);return CsvRows("Reporte08-Clientes-Recurrentes.csv",["Cliente","Documento","Órdenes","Completadas","Última orden"],r.Rows.Select(x=>new object[]{x.Cliente,x.Documento,x.TotalOrdenes,x.Completadas,x.UltimaOrden}));}
    private async Task<(string,string[],IReadOnlyList<string[]>)> Csv9(ReportFilterModel f){var r=await reportes.EficienciaTecnicosAsync(f);return CsvRows("Reporte09-Eficiencia-Tecnico.csv",["Técnico","Asignadas","Completadas","Pendientes","Tasa %","Promedio horas","Cumplimiento %"],r.Rows.Select(x=>new object[]{x.Tecnico,x.Asignadas,x.Completadas,x.Pendientes,x.TasaFinalizacion,x.PromedioHoras,x.CumplimientoEstimado}));}
    private async Task<(string,string[],IReadOnlyList<string[]>)> Csv10(ReportFilterModel f){var r=await reportes.CostosReparacionAsync(f);return CsvRows("Reporte10-Costos-Reparacion.csv",["Orden","Cliente","Costo servicios COP","Costo materiales COP","Costo total COP","Ingreso neto COP","Margen COP","Facturación"],r.Rows.Select(x=>new object[]{x.NumeroOrden,x.Cliente,x.CostoServicios,x.CostoMateriales,x.CostoTotal,x.IngresoNeto,x.MargenEstimado,x.EstadoFacturacion}));}
    private async Task<(string,string[],IReadOnlyList<string[]>)> Csv11(ReportFilterModel f){var r=await reportes.OrdenesEnProcesoAsync(f);return CsvRows("Reporte11-Ordenes-En-Proceso.csv",["Orden","Técnico","Cliente","Equipo","Estado","Inicio","Entrega estimada","Días proceso","Retrasada"],r.Rows.Select(x=>new object[]{x.NumeroOrden,x.Tecnico,x.Cliente,x.Equipo,x.Estado,x.FechaInicio,x.FechaEstimada,x.DiasProceso,x.Retrasada?"Sí":"No"}));}
    private async Task<(string,string[],IReadOnlyList<string[]>)> Csv12(ReportFilterModel f){var r=await reportes.MaterialesUtilizadosAsync(f);return CsvRows("Reporte12-Materiales-Utilizados.csv",["Código","Material","Cantidad","Órdenes","Costo histórico COP"],r.Rows.Select(x=>new object[]{x.Codigo,x.Nombre,x.CantidadUtilizada,x.NumeroOrdenes,x.CostoHistoricoTotal}));}
    private async Task<(string,string[],IReadOnlyList<string[]>)> Csv13(ReportFilterModel f){var r=await reportes.GarantiasActivasAsync(f);return CsvRows("Reporte13-Garantias-Activas.csv",["Orden","Cliente","Equipo","Inicio","Vencimiento","Días restantes","Condiciones"],r.Rows.Select(x=>new object[]{x.NumeroOrden,x.Cliente,x.Equipo,x.FechaInicio,x.FechaVencimiento,x.DiasRestantes,x.Condiciones}));}
    private async Task<(string,string[],IReadOnlyList<string[]>)> Csv14(ReportFilterModel f){var r=await reportes.EquiposPorMarcaAsync(f);return CsvRows("Reporte14-Equipos-Por-Marca.csv",["Marca","Equipos","Órdenes","Equipos reparados"],r.Rows.Select(x=>new object[]{x.Marca,x.CantidadEquipos,x.NumeroOrdenes,x.EquiposReparados}));}
    private async Task<(string,string[],IReadOnlyList<string[]>)> Csv15(ReportFilterModel f){var r=await reportes.ProductividadMensualAsync(f);return CsvRows("Reporte15-Productividad-Mensual.csv",["Año","Mes","Órdenes recibidas","Reparaciones completadas","Órdenes cerradas","Servicios realizados","Facturación COP","Costos COP"],r.Rows.Select(x=>new object[]{x.Anio,x.Mes,x.OrdenesRecibidas,x.ReparacionesCompletadas,x.OrdenesCerradas,x.ServiciosRealizados,x.Facturacion,x.CostosCompletados}));}
}
