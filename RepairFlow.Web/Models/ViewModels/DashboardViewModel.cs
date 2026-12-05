using RepairFlow.Web.Models.Enums;

namespace RepairFlow.Web.Models.ViewModels;

public class DashboardViewModel
{
    public int TotalOrdenes { get; set; }
    public int OrdenesAbiertas { get; set; }
    public int OrdenesEnProceso { get; set; }
    public int OrdenesCompletadas { get; set; }
    public decimal FacturacionMes { get; set; }
    public decimal PagosPendientes { get; set; }
    public int GarantiasActivas { get; set; }
    public int MaterialesStockBajo { get; set; }
    public IReadOnlyList<EstadoCantidadItem> Estados { get; set; } = [];
    public IReadOnlyList<MesCantidadItem> ActividadMensual { get; set; } = [];
    public IReadOnlyList<TecnicoProductividadItem> Tecnicos { get; set; } = [];
    public IReadOnlyList<ServicioFrecuenciaItem> ServiciosFrecuentes { get; set; } = [];
    public IReadOnlyList<OrdenRecienteItem> OrdenesRecientes { get; set; } = [];
    public IReadOnlyList<MaterialAlertaItem> MaterialesAlerta { get; set; } = [];
    public IReadOnlyList<GarantiaProximaItem> GarantiasProximas { get; set; } = [];
}

public record EstadoCantidadItem(EstadoOrden Estado, int Cantidad);
public record MesCantidadItem(string Mes, int Recibidas, int Completadas);
public record TecnicoProductividadItem(string Tecnico, int Asignadas, int Completadas);
public record ServicioFrecuenciaItem(string Servicio, int Cantidad);
public record OrdenRecienteItem(int Id, string NumeroOrden, string Cliente, string Equipo, string Tecnico, EstadoOrden Estado, PrioridadOrden Prioridad, DateTime FechaRecepcion);
public record MaterialAlertaItem(int Id, string Codigo, string Nombre, int Stock, int StockMinimo);
public record GarantiaProximaItem(int Id, string NumeroOrden, string Cliente, string Equipo, DateTime FechaVencimiento);
