using RepairFlow.Web.Models.Enums;

namespace RepairFlow.Web.Models.ViewModels;

public class ReportFilterModel
{
    public DateTime? Desde { get; set; }
    public DateTime? Hasta { get; set; }
}

public class ReportResult<T>
{
    public int ReportNumber { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Methodology { get; init; } = string.Empty;
    public ReportFilterModel Filter { get; init; } = new();
    public IReadOnlyList<T> Rows { get; init; } = Array.Empty<T>();
    public decimal SummaryValue { get; init; }
    public string SummaryLabel { get; init; } = string.Empty;
}

public record OrdenAbiertaRow(string NumeroOrden, string Cliente, string Equipo, string Tecnico, DateTime FechaRecepcion, EstadoOrden Estado, PrioridadOrden Prioridad, int DiasAbiertos);
public record OrdenCerradaRow(string NumeroOrden, string Cliente, string Equipo, string Tecnico, DateTime? FechaFinalizacion, DateTime? FechaEntrega);
public record OrdenesTecnicoRow(string Tecnico, int TotalAsignadas, int EnProceso, int Reparadas, int Cerradas, int Canceladas);
public record TiempoReparacionRow(string Tecnico, int OrdenesValidas, double PromedioHoras);
public record EquipoReparadoRow(string TipoEquipo, string Marca, string Modelo, string Cliente, string NumeroSerie, int ReparacionesCompletadas);
public record ServicioFrecuenteRow(string Servicio, int CantidadTotal, int NumeroOrdenes);
public record FacturacionMensualRow(int Anio, int Mes, int CantidadFacturas, decimal Subtotal, decimal Descuentos, decimal Impuestos, decimal TotalFacturado, decimal TotalPagado, decimal SaldoPendiente);
public record ClienteRecurrenteRow(string Cliente, string Documento, int TotalOrdenes, int Completadas, DateTime UltimaOrden);
public record EficienciaTecnicoRow(string Tecnico, int Asignadas, int Completadas, int Pendientes, decimal TasaFinalizacion, double PromedioHoras, decimal CumplimientoEstimado);
public record CostoReparacionRow(string NumeroOrden, string Cliente, decimal CostoServicios, decimal CostoMateriales, decimal CostoTotal, decimal IngresoNeto, decimal MargenEstimado, string EstadoFacturacion);
public record OrdenEnProcesoRow(string NumeroOrden, string Tecnico, string Cliente, string Equipo, EstadoOrden Estado, DateTime? FechaInicio, DateTime? FechaEstimada, int DiasProceso, bool Retrasada);
public record MaterialUtilizadoRow(string Codigo, string Nombre, int CantidadUtilizada, int NumeroOrdenes, decimal CostoHistoricoTotal);
public record GarantiaActivaRow(string NumeroOrden, string Cliente, string Equipo, DateTime FechaInicio, DateTime FechaVencimiento, int DiasRestantes, string Condiciones);
public record EquipoMarcaRow(string Marca, int CantidadEquipos, int NumeroOrdenes, int EquiposReparados);
public record ProductividadMensualRow(int Anio, int Mes, int OrdenesRecibidas, int ReparacionesCompletadas, int OrdenesCerradas, int ServiciosRealizados, decimal Facturacion, decimal CostosCompletados);
