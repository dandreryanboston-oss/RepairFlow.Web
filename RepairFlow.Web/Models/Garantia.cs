using System.ComponentModel.DataAnnotations;
using RepairFlow.Web.Models.Enums;

namespace RepairFlow.Web.Models
{
    public class Garantia
    {
        public int Id { get; set; }
        public int OrdenTrabajoId { get; set; }
        public DateTime FechaInicio { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "La fecha de vencimiento de la garantía es obligatoria.")]
        public DateTime FechaVencimiento { get; set; }

        [Required(ErrorMessage = "Las condiciones de la garantía son obligatorias.")]
        [StringLength(1000, ErrorMessage = "Las condiciones no pueden superar los 1000 caracteres.")]
        public string Condiciones { get; set; } = string.Empty;

        public EstadoGarantia Estado { get; set; } = EstadoGarantia.Activa;

        public OrdenTrabajo OrdenTrabajo { get; set; } = null!;
    }
}
