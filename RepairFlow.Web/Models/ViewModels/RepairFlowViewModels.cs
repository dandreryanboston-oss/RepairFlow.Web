using System.ComponentModel.DataAnnotations;
using RepairFlow.Web.Models.Enums;

namespace RepairFlow.Web.Models.ViewModels;

public class ClienteInputModel
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Nombre { get; set; } = string.Empty;
    [Required, StringLength(100)] public string Apellido { get; set; } = string.Empty;
    [Required, StringLength(20)] public string TipoDocumento { get; set; } = "CC";
    [Required, StringLength(50)] public string NumeroDocumento { get; set; } = string.Empty;
    [Required, Phone, StringLength(30)] public string Telefono { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(256)] public string Correo { get; set; } = string.Empty;
    [Required, StringLength(300)] public string Direccion { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}

public class MarcaInputModel
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Nombre { get; set; } = string.Empty;
    [StringLength(300)] public string? Descripcion { get; set; }
}

public class EquipoInputModel
{
    public int Id { get; set; }
    [Required] public int ClienteId { get; set; }
    [Required] public int MarcaId { get; set; }
    [Required, StringLength(100)] public string TipoEquipo { get; set; } = string.Empty;
    [Required, StringLength(150)] public string Modelo { get; set; } = string.Empty;
    [StringLength(100)] public string? NumeroSerie { get; set; }
    [StringLength(500)] public string? Descripcion { get; set; }
}

public class TecnicoInputModel
{
    public int Id { get; set; }
    [Required] public string UsuarioId { get; set; } = string.Empty;
    [Required, StringLength(100)] public string Nombre { get; set; } = string.Empty;
    [Required, StringLength(100)] public string Apellido { get; set; } = string.Empty;
    [Required, StringLength(150)] public string Especialidad { get; set; } = string.Empty;
    [Phone, StringLength(30)] public string? Telefono { get; set; }
    [Required, EmailAddress, StringLength(256)] public string Correo { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}

public class ServicioInputModel
{
    public int Id { get; set; }
    [Required, StringLength(150)] public string Nombre { get; set; } = string.Empty;
    [StringLength(500)] public string? Descripcion { get; set; }
    [Range(typeof(decimal), "0.01", "999999999999999999999999999999")] public decimal Precio { get; set; }
    [Range(typeof(decimal), "0", "999999999999999999999999999999")] public decimal Costo { get; set; }
    public bool Activo { get; set; } = true;
}

public class MaterialInputModel
{
    public int Id { get; set; }
    [Required, StringLength(50)] public string Codigo { get; set; } = string.Empty;
    [Required, StringLength(150)] public string Nombre { get; set; } = string.Empty;
    [StringLength(500)] public string? Descripcion { get; set; }
    [Range(0, 1000000)] public int Stock { get; set; }
    [Range(0, 1000000)] public int StockMinimo { get; set; }
    [Range(typeof(decimal), "0", "999999999999999999999999999999")] public decimal CostoUnitario { get; set; }
    [Range(typeof(decimal), "0.01", "999999999999999999999999999999")] public decimal PrecioVenta { get; set; }
    public bool Activo { get; set; } = true;
}

public class OrdenInputModel
{
    public int Id { get; set; }
    [Required] public int EquipoId { get; set; }
    public int? TecnicoId { get; set; }
    [Required] public DateTime FechaRecepcion { get; set; } = DateTime.Now;
    [Required] public DateTime? FechaEstimadaEntrega { get; set; }
    [Required, StringLength(2000)] public string ProblemaReportado { get; set; } = string.Empty;
    [StringLength(2000)] public string? Diagnostico { get; set; }
    [StringLength(2000)] public string? Solucion { get; set; }
    [StringLength(2000)] public string? Observaciones { get; set; }
    public EstadoOrden Estado { get; set; } = EstadoOrden.Recibida;
    public PrioridadOrden Prioridad { get; set; } = PrioridadOrden.Media;
}

public class CambioEstadoModel
{
    [Required] public EstadoOrden EstadoNuevo { get; set; }
    [StringLength(1000)] public string? Comentario { get; set; }
}

public class DetalleServicioInputModel
{
    [Required] public int ServicioId { get; set; }
    [Range(1, 100000)] public int Cantidad { get; set; } = 1;
}

public class DetalleMaterialInputModel
{
    [Required] public int MaterialId { get; set; }
    [Range(1, 100000)] public int Cantidad { get; set; } = 1;
}

public class FacturaInputModel
{
    [Required] public int OrdenTrabajoId { get; set; }
    [Range(typeof(decimal), "0", "999999999999999999999999999999")] public decimal Descuento { get; set; }
}

public class PagoInputModel
{
    [Required] public int FacturaId { get; set; }
    [Range(typeof(decimal), "0.01", "999999999999999999999999999999")] public decimal Monto { get; set; }
    public MetodoPago MetodoPago { get; set; } = MetodoPago.Efectivo;
    [StringLength(100)] public string? Referencia { get; set; }
    [StringLength(500)] public string? Observaciones { get; set; }
}

public class GarantiaInputModel
{
    [Required] public int OrdenTrabajoId { get; set; }
    [Required] public DateTime FechaInicio { get; set; } = DateTime.Today;
    [Required] public DateTime FechaVencimiento { get; set; } = DateTime.Today.AddMonths(3);
    [Required, StringLength(1000)] public string Condiciones { get; set; } = "Cubre mano de obra y repuestos intervenidos bajo uso normal.";
}
