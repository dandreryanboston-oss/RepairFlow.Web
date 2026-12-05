using System.ComponentModel.DataAnnotations;
using RepairFlow.Web.Models.Enums;

namespace RepairFlow.Web.Models
{
    public class OrdenTrabajo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El número de orden es obligatorio.")]
        [StringLength(50, ErrorMessage = "El número de orden no puede superar los 50 caracteres.")]
        public string NumeroOrden { get; set; } = string.Empty;

        public int EquipoId { get; set; }
        public int? TecnicoId { get; set; }

        public DateTime FechaRecepcion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaEstimadaEntrega { get; set; }
        public DateTime? FechaFinalizacion { get; set; }
        public DateTime? FechaEntrega { get; set; }

        [Required(ErrorMessage = "El problema reportado es obligatorio.")]
        [StringLength(2000, ErrorMessage = "El problema reportado no puede superar los 2000 caracteres.")]
        public string ProblemaReportado { get; set; } = string.Empty;

        [StringLength(2000, ErrorMessage = "El diagnóstico no puede superar los 2000 caracteres.")]
        public string? Diagnostico { get; set; }

        [StringLength(2000, ErrorMessage = "La solución no puede superar los 2000 caracteres.")]
        public string? Solucion { get; set; }

        public EstadoOrden Estado { get; set; } = EstadoOrden.Recibida;
        public PrioridadOrden Prioridad { get; set; } = PrioridadOrden.Media;

        [StringLength(2000, ErrorMessage = "Las observaciones no pueden superar los 2000 caracteres.")]
        public string? Observaciones { get; set; }

        public Equipo Equipo { get; set; } = null!;
        public Tecnico? Tecnico { get; set; }
        public Factura? Factura { get; set; }
        public ICollection<DetalleServicio> DetallesServicio { get; set; } = new List<DetalleServicio>();
        public ICollection<DetalleMaterial> DetallesMaterial { get; set; } = new List<DetalleMaterial>();
        public ICollection<Garantia> Garantias { get; set; } = new List<Garantia>();
        public ICollection<Seguimiento> Seguimientos { get; set; } = new List<Seguimiento>();
    }
}
