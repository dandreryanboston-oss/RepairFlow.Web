using Microsoft.EntityFrameworkCore;
using RepairFlow.Web.Data;
using RepairFlow.Web.Models.Enums;
using RepairFlow.Web.Models.ViewModels;

namespace RepairFlow.Web.Services;

public class ReportesService(ApplicationDbContext context)
{
    private const int DefaultDays = 365;

    private static void NormalizeFilter(ReportFilterModel filter)
    {
        if (filter.Desde.HasValue && filter.Hasta.HasValue && filter.Desde.Value > filter.Hasta.Value)
            throw new ArgumentException("La fecha inicial no puede ser posterior a la fecha final.");
    }

    private static bool InRange(DateTime date, ReportFilterModel filter)
        => (!filter.Desde.HasValue || date >= filter.Desde.Value.Date)
           && (!filter.Hasta.HasValue || date < filter.Hasta.Value.Date.AddDays(1));

    public async Task<ReportResult<OrdenAbiertaRow>> OrdenesAbiertasAsync(ReportFilterModel filter)
    {
        NormalizeFilter(filter); var now = DateTime.UtcNow;
        var open = new[] { EstadoOrden.Recibida, EstadoOrden.Asignada, EstadoOrden.EnDiagnostico, EstadoOrden.EnReparacion, EstadoOrden.EsperandoRepuestos };
        var query = context.OrdenesTrabajo.AsNoTracking()
            .Include(o => o.Equipo).ThenInclude(e => e.Cliente)
            .Include(o => o.Tecnico)
            .Where(o => open.Contains(o.Estado));
        var list = await query.OrderByDescending(o => o.FechaRecepcion).ToListAsync();
        var rows = list.Where(o => InRange(o.FechaRecepcion, filter)).Select(o => new OrdenAbiertaRow(o.NumeroOrden,
            $"{o.Equipo.Cliente.Nombre} {o.Equipo.Cliente.Apellido}", $"{o.Equipo.TipoEquipo} {o.Equipo.Modelo}",
            o.Tecnico is null ? "Sin asignar" : $"{o.Tecnico.Nombre} {o.Tecnico.Apellido}", o.FechaRecepcion, o.Estado, o.Prioridad,
            Math.Max(0, (now.Date-o.FechaRecepcion.Date).Days))).ToList();
        return new ReportResult<OrdenAbiertaRow> { ReportNumber=1, Title="Órdenes abiertas", Description="Órdenes operativamente abiertas. Incluye recibida, asignada, diagnóstico, reparación y espera de repuestos; excluye reparada, entregada, cerrada y cancelada.", Methodology="Clasificación según EstadoOrden.", Filter=filter, Rows=rows, SummaryValue=rows.Count, SummaryLabel="órdenes abiertas" }; 
    }

    public async Task<ReportResult<OrdenCerradaRow>> OrdenesCerradasAsync(ReportFilterModel filter)
    {
        NormalizeFilter(filter);
        var list = await context.OrdenesTrabajo.AsNoTracking().Include(o=>o.Equipo).ThenInclude(e=>e.Cliente).Include(o=>o.Tecnico)
            .Where(o=>o.Estado==EstadoOrden.Cerrada).OrderByDescending(o=>o.FechaFinalizacion).ToListAsync();
        var rows=list.Where(o=>InRange(o.FechaRecepcion,filter)).Select(o=>new OrdenCerradaRow(o.NumeroOrden,$"{o.Equipo.Cliente.Nombre} {o.Equipo.Cliente.Apellido}",$"{o.Equipo.TipoEquipo} {o.Equipo.Modelo}",o.Tecnico is null?"Sin asignar":$"{o.Tecnico.Nombre} {o.Tecnico.Apellido}",o.FechaFinalizacion,o.FechaEntrega)).ToList();
        return new ReportResult<OrdenCerradaRow>{ReportNumber=2,Title="Órdenes cerradas",Description="Órdenes cuyo estado actual es Cerrada.",Methodology="Se usa EstadoOrden.Cerrada.",Filter=filter,Rows=rows,SummaryValue=rows.Count,SummaryLabel="órdenes cerradas"};
    }

    public async Task<ReportResult<OrdenesTecnicoRow>> OrdenesPorTecnicoAsync(ReportFilterModel filter)
    {
        NormalizeFilter(filter);
        var tecnicos=await context.Tecnicos.AsNoTracking().OrderBy(t=>t.Apellido).ThenBy(t=>t.Nombre).ToListAsync();
        var ordersQuery=context.OrdenesTrabajo.AsNoTracking().Where(o=>o.TecnicoId!=null);
        if(filter.Desde.HasValue) ordersQuery=ordersQuery.Where(o=>o.FechaRecepcion>=filter.Desde.Value.Date);
        if(filter.Hasta.HasValue) ordersQuery=ordersQuery.Where(o=>o.FechaRecepcion<filter.Hasta.Value.Date.AddDays(1));
        var orders=await ordersQuery.ToListAsync();
        var rows=tecnicos.Select(t=>{var assigned=orders.Where(o=>o.TecnicoId==t.Id).ToList();return new OrdenesTecnicoRow($"{t.Nombre} {t.Apellido}",assigned.Count,assigned.Count(o=>o.Estado is EstadoOrden.Asignada or EstadoOrden.EnDiagnostico or EstadoOrden.EnReparacion or EstadoOrden.EsperandoRepuestos),assigned.Count(o=>o.Estado==EstadoOrden.Reparada),assigned.Count(o=>o.Estado==EstadoOrden.Cerrada),assigned.Count(o=>o.Estado==EstadoOrden.Cancelada));}).ToList();
        return new ReportResult<OrdenesTecnicoRow>{ReportNumber=3,Title="Órdenes por técnico",Description="Distribución de órdenes asignadas por técnico.",Methodology="En proceso incluye asignada, diagnóstico, reparación y espera de repuestos.",Filter=filter,Rows=rows,SummaryValue=rows.Sum(r=>r.TotalAsignadas),SummaryLabel="órdenes asignadas"};
    }

    public async Task<ReportResult<TiempoReparacionRow>> TiempoPromedioAsync(ReportFilterModel filter)
    {
        NormalizeFilter(filter);
        var repairs=await context.OrdenesTrabajo.AsNoTracking().Include(o=>o.Tecnico).Where(o=>o.FechaInicio!=null&&o.FechaFinalizacion!=null&&o.FechaFinalizacion>=o.FechaInicio).ToListAsync();
        var valid=repairs.Where(o=>InRange(o.FechaRecepcion,filter)).ToList();
        var overall=valid.GroupBy(o=>o.Tecnico==null?"Sin asignar":$"{o.Tecnico.Nombre} {o.Tecnico.Apellido}").Select(g=>new TiempoReparacionRow(g.Key,g.Count(),g.Average(o=>(o.FechaFinalizacion!.Value-o.FechaInicio!.Value).TotalHours))).OrderByDescending(r=>r.PromedioHoras).ToList();
        var summary=valid.Count==0?0:valid.Average(o=>(o.FechaFinalizacion!.Value-o.FechaInicio!.Value).TotalHours);
        return new ReportResult<TiempoReparacionRow>{ReportNumber=4,Title="Tiempo promedio de reparación",Description="Promedio de duración usando FechaInicio y FechaFinalizacion.",Methodology="Se excluyen fechas faltantes o fechas finales anteriores al inicio.",Filter=filter,Rows=overall,SummaryValue=(decimal)summary,SummaryLabel="horas promedio"};
    }

    public async Task<ReportResult<EquipoReparadoRow>> EquiposReparadosAsync(ReportFilterModel filter)
    {
        NormalizeFilter(filter);
        var completed=new[]{EstadoOrden.Reparada,EstadoOrden.Entregada,EstadoOrden.Cerrada};
        var orders=await context.OrdenesTrabajo.AsNoTracking().Include(o=>o.Equipo).ThenInclude(e=>e.Marca).Include(o=>o.Equipo).ThenInclude(e=>e.Cliente).Where(o=>completed.Contains(o.Estado)).ToListAsync();
        var rows=orders.Where(o=>InRange(o.FechaRecepcion,filter)).GroupBy(o=>o.EquipoId).Select(g=>{var o=g.First().Equipo;return new EquipoReparadoRow(o.TipoEquipo,o.Marca.Nombre,o.Modelo,$"{o.Cliente.Nombre} {o.Cliente.Apellido}",o.NumeroSerie??"Sin serie",g.Count());}).OrderByDescending(r=>r.ReparacionesCompletadas).ToList();
        return new ReportResult<EquipoReparadoRow>{ReportNumber=5,Title="Equipos reparados",Description="Equipos con al menos un registro de reparación completada.",Methodology="Reparada, entregada o cerrada; cuenta distinta por equipo y reparaciones por equipo.",Filter=filter,Rows=rows,SummaryValue=rows.Count,SummaryLabel="equipos distintos"};
    }

    public async Task<ReportResult<ServicioFrecuenteRow>> ServiciosFrecuentesAsync(ReportFilterModel filter)
    {
        NormalizeFilter(filter);
        var details=await context.DetallesServicio.AsNoTracking().Include(d=>d.Servicio).Include(d=>d.OrdenTrabajo).Where(d=>d.OrdenTrabajo.Estado!=EstadoOrden.Cancelada).ToListAsync();
        var rows=details.Where(d=>InRange(d.OrdenTrabajo.FechaRecepcion,filter)).GroupBy(d=>d.Servicio.Nombre).Select(g=>new ServicioFrecuenteRow(g.Key,g.Sum(d=>d.Cantidad),g.Select(d=>d.OrdenTrabajoId).Distinct().Count())).OrderByDescending(r=>r.CantidadTotal).ThenBy(r=>r.Servicio).ToList();
        return new ReportResult<ServicioFrecuenteRow>{ReportNumber=6,Title="Servicios más frecuentes",Description="Servicios ordenados por cantidad histórica utilizada.",Methodology="Se excluyen órdenes canceladas y se cuentan órdenes distintas por servicio.",Filter=filter,Rows=rows,SummaryValue=rows.Sum(r=>r.CantidadTotal),SummaryLabel="servicios realizados"};
    }

    public async Task<ReportResult<FacturacionMensualRow>> FacturacionMensualAsync(ReportFilterModel filter)
    {
        NormalizeFilter(filter);
        var invoices=await context.Facturas.AsNoTracking().Include(f=>f.Pagos).Where(f=>f.Estado!=EstadoFactura.Anulada).ToListAsync();
        var rows=invoices.Where(f=>InRange(f.FechaEmision,filter)).GroupBy(f=>new{f.FechaEmision.Year,f.FechaEmision.Month}).Select(g=>{var totalPaid=g.Sum(f=>f.Pagos.Sum(p=>p.Monto));var total=g.Sum(f=>f.Total);return new FacturacionMensualRow(g.Key.Year,g.Key.Month,g.Count(),g.Sum(f=>f.Subtotal),g.Sum(f=>f.Descuento),g.Sum(f=>f.Impuesto),total,totalPaid,Math.Max(0,total-totalPaid));}).OrderBy(r=>r.Anio).ThenBy(r=>r.Mes).ToList();
        var total=rows.Sum(r=>r.TotalFacturado);
        return new ReportResult<FacturacionMensualRow>{ReportNumber=7,Title="Facturación mensual",Description="Facturación no anulada agrupada por año y mes.",Methodology="Saldo = total facturado menos pagos registrados; facturas pagadas no se duplican.",Filter=filter,Rows=rows,SummaryValue=total,SummaryLabel="COP facturados"};
    }

    public async Task<ReportResult<ClienteRecurrenteRow>> ClientesRecurrentesAsync(ReportFilterModel filter)
    {
        NormalizeFilter(filter);
        var completed=new[]{EstadoOrden.Reparada,EstadoOrden.Entregada,EstadoOrden.Cerrada};
        var orders=await context.OrdenesTrabajo.AsNoTracking().Include(o=>o.Equipo).ThenInclude(e=>e.Cliente).Where(o=>o.Estado!=EstadoOrden.Cancelada).ToListAsync();
        var rows=orders.Where(o=>InRange(o.FechaRecepcion,filter)).GroupBy(o=>o.Equipo.ClienteId).Select(g=>{var c=g.First().Equipo.Cliente;return new ClienteRecurrenteRow($"{c.Nombre} {c.Apellido}",c.NumeroDocumento,g.Count(),g.Count(o=>completed.Contains(o.Estado)),g.Max(o=>o.FechaRecepcion));}).Where(r=>r.TotalOrdenes>=2).OrderByDescending(r=>r.TotalOrdenes).ThenBy(r=>r.Cliente).ToList();
        return new ReportResult<ClienteRecurrenteRow>{ReportNumber=8,Title="Clientes recurrentes",Description="Clientes propietarios de equipos con al menos dos órdenes no canceladas.",Methodology="Se agrupa por ClienteId.",Filter=filter,Rows=rows,SummaryValue=rows.Count,SummaryLabel="clientes recurrentes"};
    }

    public async Task<ReportResult<EficienciaTecnicoRow>> EficienciaTecnicosAsync(ReportFilterModel filter)
    {
        NormalizeFilter(filter);
        var tecnicos=await context.Tecnicos.AsNoTracking().ToListAsync();
        var ordersQuery=context.OrdenesTrabajo.AsNoTracking().Where(o=>o.TecnicoId!=null);
        if(filter.Desde.HasValue) ordersQuery=ordersQuery.Where(o=>o.FechaRecepcion>=filter.Desde.Value.Date);
        if(filter.Hasta.HasValue) ordersQuery=ordersQuery.Where(o=>o.FechaRecepcion<filter.Hasta.Value.Date.AddDays(1));
        var orders=await ordersQuery.ToListAsync();
        var completedStates=new[]{EstadoOrden.Reparada,EstadoOrden.Entregada,EstadoOrden.Cerrada};

        var rows=tecnicos.Select(t=>{var assigned=orders.Where(o=>o.TecnicoId==t.Id&&InRange(o.FechaRecepcion,filter)).ToList();var nonCancelled=assigned.Where(o=>o.Estado!=EstadoOrden.Cancelada).ToList();var completed=assigned.Where(o=>completedStates.Contains(o.Estado)).ToList();var validDuration=completed.Where(o=>o.FechaInicio!=null&&o.FechaFinalizacion!=null&&o.FechaFinalizacion>=o.FechaInicio).ToList();var avg=validDuration.Count==0?0:validDuration.Average(o=>(o.FechaFinalizacion!.Value-o.FechaInicio!.Value).TotalHours);var onTime=completed.Where(o=>o.FechaEstimadaEntrega!=null&&o.FechaFinalizacion!=null&&o.FechaFinalizacion<=o.FechaEstimadaEntrega).ToList();var estimatedCount=completed.Count(o=>o.FechaEstimadaEntrega!=null&&o.FechaFinalizacion!=null);var rate=nonCancelled.Count==0?0:(decimal)completed.Count*100/nonCancelled.Count;var punctual=estimatedCount==0?0:(decimal)onTime.Count*100/estimatedCount;return new EficienciaTecnicoRow($"{t.Nombre} {t.Apellido}",assigned.Count,completed.Count,nonCancelled.Count-completed.Count,Math.Round(rate,2),avg,Math.Round(punctual,2));}).OrderByDescending(r=>r.TasaFinalizacion).ToList();
        return new ReportResult<EficienciaTecnicoRow>{ReportNumber=9,Title="Eficiencia por técnico",Description="Desempeño medible por asignación y cumplimiento.",Methodology="Finalización = completadas / no canceladas × 100. Cumplimiento = finalizadas antes o en fecha estimada / completadas con fecha válida × 100.",Filter=filter,Rows=rows};
    }

    public async Task<ReportResult<CostoReparacionRow>> CostosReparacionAsync(ReportFilterModel filter)
    {
        NormalizeFilter(filter);
        var completedStates=new[]{EstadoOrden.Reparada,EstadoOrden.Entregada,EstadoOrden.Cerrada};
        var orders=await context.OrdenesTrabajo.AsNoTracking().Include(o=>o.Equipo).ThenInclude(e=>e.Cliente).Include(o=>o.DetallesServicio).Include(o=>o.DetallesMaterial).Include(o=>o.Factura).Where(o=>o.Estado!=EstadoOrden.Cancelada).ToListAsync();
        var rows=orders.Where(o=>InRange(o.FechaRecepcion,filter)).Select(o=>{var costServices=o.DetallesServicio.Sum(d=>d.CostoUnitario*d.Cantidad);var costMaterials=o.DetallesMaterial.Sum(d=>d.CostoUnitario*d.Cantidad);var total=costServices+costMaterials;var net=o.Factura is null?0:o.Factura.Subtotal-o.Factura.Descuento;var margin=o.Factura is null?0:net-total;return new CostoReparacionRow(o.NumeroOrden,$"{o.Equipo.Cliente.Nombre} {o.Equipo.Cliente.Apellido}",costServices,costMaterials,total,net,margin,o.Factura is null?"No facturada":o.Factura.Estado.ToString());}).OrderByDescending(r=>r.CostoTotal).ToList();
        return new ReportResult<CostoReparacionRow>{ReportNumber=10,Title="Costos de reparación",Description="Costos históricos por detalle de servicio y material.",Methodology="No usa precios actuales. Margen = ingreso neto de factura menos costo histórico; sin factura se muestra ingreso cero.",Filter=filter,Rows=rows,SummaryValue=rows.Sum(r=>r.CostoTotal),SummaryLabel="COP costo histórico"};
    }

    public async Task<ReportResult<OrdenEnProcesoRow>> OrdenesEnProcesoAsync(ReportFilterModel filter)
    {
        NormalizeFilter(filter);var now=DateTime.UtcNow;
        var states=new[]{EstadoOrden.EnDiagnostico,EstadoOrden.EnReparacion,EstadoOrden.EsperandoRepuestos};
        var list=await context.OrdenesTrabajo.AsNoTracking().Include(o=>o.Equipo).ThenInclude(e=>e.Cliente).Include(o=>o.Tecnico).Where(o=>states.Contains(o.Estado)).ToListAsync();
        var rows=list.Where(o=>InRange(o.FechaRecepcion,filter)).Select(o=>new OrdenEnProcesoRow(o.NumeroOrden,o.Tecnico is null?"Sin asignar":$"{o.Tecnico.Nombre} {o.Tecnico.Apellido}",$"{o.Equipo.Cliente.Nombre} {o.Equipo.Cliente.Apellido}",$"{o.Equipo.TipoEquipo} {o.Equipo.Modelo}",o.Estado,o.FechaInicio,o.FechaEstimadaEntrega,o.FechaInicio is null?0:(now-o.FechaInicio.Value).Days,o.FechaEstimadaEntrega is not null&&now.Date>o.FechaEstimadaEntrega.Value.Date)).ToList();
        return new ReportResult<OrdenEnProcesoRow>{ReportNumber=11,Title="Órdenes en proceso",Description="Órdenes en diagnóstico, reparación o esperando repuestos.",Methodology="El indicador de retraso compara la fecha actual con FechaEstimadaEntrega.",Filter=filter,Rows=rows,SummaryValue=rows.Count,SummaryLabel="órdenes en proceso"};
    }

    public async Task<ReportResult<MaterialUtilizadoRow>> MaterialesUtilizadosAsync(ReportFilterModel filter)
    {
        NormalizeFilter(filter);
        var details=await context.DetallesMaterial.AsNoTracking().Include(d=>d.Material).Include(d=>d.OrdenTrabajo).Where(d=>d.OrdenTrabajo.Estado!=EstadoOrden.Cancelada).ToListAsync();
        var rows=details.Where(d=>InRange(d.OrdenTrabajo.FechaRecepcion,filter)).GroupBy(d=>d.MaterialId).Select(g=>{var m=g.First().Material;return new MaterialUtilizadoRow(m.Codigo,m.Nombre,g.Sum(d=>d.Cantidad),g.Select(d=>d.OrdenTrabajoId).Distinct().Count(),g.Sum(d=>d.CostoUnitario*d.Cantidad));}).OrderByDescending(r=>r.CantidadUtilizada).ToList();
        return new ReportResult<MaterialUtilizadoRow>{ReportNumber=12,Title="Materiales utilizados",Description="Consumo agregado de materiales con costos históricos.",Methodology="Excluye órdenes canceladas y usa DetalleMaterial.CostoUnitario histórico.",Filter=filter,Rows=rows,SummaryValue=rows.Sum(r=>r.CostoHistoricoTotal),SummaryLabel="COP costo histórico"};
    }

    public async Task<ReportResult<GarantiaActivaRow>> GarantiasActivasAsync(ReportFilterModel filter)
    {
        NormalizeFilter(filter);var today=DateTime.UtcNow.Date;
        var list=await context.Garantias.AsNoTracking().Include(g=>g.OrdenTrabajo).ThenInclude(o=>o.Equipo).ThenInclude(e=>e.Cliente).Where(g=>g.Estado!=EstadoGarantia.Anulada&&g.FechaInicio<=today&&g.FechaVencimiento>=today).ToListAsync();
        var rows=list.Where(g=>InRange(g.FechaInicio,filter)).Select(g=>new GarantiaActivaRow(g.OrdenTrabajo.NumeroOrden,$"{g.OrdenTrabajo.Equipo.Cliente.Nombre} {g.OrdenTrabajo.Equipo.Cliente.Apellido}",$"{g.OrdenTrabajo.Equipo.TipoEquipo} {g.OrdenTrabajo.Equipo.Modelo}",g.FechaInicio,g.FechaVencimiento,(g.FechaVencimiento.Date-today).Days,g.Condiciones)).OrderBy(r=>r.FechaVencimiento).ToList();
        return new ReportResult<GarantiaActivaRow>{ReportNumber=13,Title="Garantías activas",Description="Garantías válidas según las fechas actuales.",Methodology="No anuladas, FechaInicio <= hoy y FechaVencimiento >= hoy.",Filter=filter,Rows=rows,SummaryValue=rows.Count,SummaryLabel="garantías activas"};
    }

    public async Task<ReportResult<EquipoMarcaRow>> EquiposPorMarcaAsync(ReportFilterModel filter)
    {
        NormalizeFilter(filter);var repaired=new[]{EstadoOrden.Reparada,EstadoOrden.Entregada,EstadoOrden.Cerrada};
        var brands=await context.Marcas.AsNoTracking().OrderBy(m=>m.Nombre).ToListAsync();
        var equipments=await context.Equipos.AsNoTracking().Include(e=>e.Marca).ToListAsync();
        var orders=await context.OrdenesTrabajo.AsNoTracking().Include(o=>o.Equipo).ToListAsync();
        var rows=brands.Select(b=>{var brandEquipment=equipments.Where(e=>e.MarcaId==b.Id&&InRange(e.FechaRegistro,filter)).Select(e=>e.Id).ToHashSet();var brandOrders=orders.Where(o=>brandEquipment.Contains(o.EquipoId)).ToList();return new EquipoMarcaRow(b.Nombre,brandEquipment.Count,brandOrders.Count,brandOrders.Where(o=>repaired.Contains(o.Estado)).Select(o=>o.EquipoId).Distinct().Count());}).OrderByDescending(r=>r.CantidadEquipos).ToList();
        return new ReportResult<EquipoMarcaRow>{ReportNumber=14,Title="Equipos por marca",Description="Inventario de equipos agrupado por marca.",Methodology="Equipos distintos y órdenes asociadas sin contar equipos duplicados.",Filter=filter,Rows=rows,SummaryValue=rows.Sum(r=>r.CantidadEquipos),SummaryLabel="equipos registrados"};
    }

    public async Task<ReportResult<ProductividadMensualRow>> ProductividadMensualAsync(ReportFilterModel filter)
    {
        NormalizeFilter(filter);var from=filter.Desde??DateTime.UtcNow.AddMonths(-12).Date;var to=filter.Hasta??DateTime.UtcNow.Date;
        var orders=await context.OrdenesTrabajo.AsNoTracking().Include(o=>o.DetallesServicio).Include(o=>o.DetallesServicio).Include(o=>o.DetallesMaterial).Include(o=>o.Factura).Where(o=>o.FechaRecepcion>=from&&o.FechaRecepcion<to.AddDays(1)).ToListAsync();
        var completedStates=new[]{EstadoOrden.Reparada,EstadoOrden.Entregada,EstadoOrden.Cerrada};
        var received=orders.GroupBy(o=>new{o.FechaRecepcion.Year,o.FechaRecepcion.Month}).ToDictionary(g=>g.Key,g=>g.Count());
        var completed=orders.Where(o=>o.FechaFinalizacion!=null&&completedStates.Contains(o.Estado)&&InRange(o.FechaFinalizacion.Value,filter)).GroupBy(o=>new{Year=o.FechaFinalizacion!.Value.Year,Month=o.FechaFinalizacion.Value.Month}).ToDictionary(g=>g.Key,g=>g.ToList());
        var closed=orders.Where(o=>o.Estado==EstadoOrden.Cerrada&&o.FechaEntrega!=null&&InRange(o.FechaEntrega.Value,filter)).GroupBy(o=>new{o.FechaEntrega!.Value.Year,o.FechaEntrega.Value.Month}).ToDictionary(g=>g.Key,g=>g.Count());
        var keys=received.Keys.Concat(completed.Keys).Concat(closed.Keys).Distinct().OrderBy(k=>k.Year).ThenBy(k=>k.Month).ToList();
        var invoices=await context.Facturas.AsNoTracking().Include(f=>f.Pagos).Where(f=>f.Estado!=EstadoFactura.Anulada&&f.FechaEmision>=from&&f.FechaEmision<to.AddDays(1)).ToListAsync();
        var billByMonth=invoices.GroupBy(f=>new{f.FechaEmision.Year,f.FechaEmision.Month}).ToDictionary(g=>g.Key,g=>g.Sum(f=>f.Total));
        var rows=keys.Select(k=>{var comp=completed.TryGetValue(k,out var c)?c:[];var receivedCount=received.TryGetValue(k,out var r)?r:0;var closedCount=closed.TryGetValue(k,out var cl)?cl:0;var serviceCount=comp.Sum(o=>o.DetallesServicio.Sum(d=>d.Cantidad));var costs=comp.Sum(o=>o.DetallesServicio.Sum(d=>d.CostoUnitario*d.Cantidad)+o.DetallesMaterial.Sum(d=>d.CostoUnitario*d.Cantidad));var billing=billByMonth.TryGetValue(k,out var b)?b:0m;return new ProductividadMensualRow(k.Year,k.Month,receivedCount,comp.Count,closedCount,serviceCount,billing,costs);}).ToList();
        return new ReportResult<ProductividadMensualRow>{ReportNumber=15,Title="Productividad mensual",Description="Actividad mensual separada por año y evento.",Methodology="Recibidas por FechaRecepcion, completadas por FechaFinalizacion, cerradas por FechaEntrega, facturación por FechaEmision.",Filter=filter,Rows=rows,SummaryValue=rows.Sum(r=>r.OrdenesRecibidas),SummaryLabel="órdenes recibidas"};
    }
}
