using System.ComponentModel.DataAnnotations;
using RepairFlow.Web.Models.Enums;

namespace RepairFlow.Web.Models
{
    public class Pago
    {
        public int Id { get; set; }
        public int FacturaId { get; set; }
        public DateTime FechaPago { get; set; } = DateTime.UtcNow;

        [Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "El monto debe ser mayor que cero.")]
        public decimal Monto { get; set; }

        public MetodoPago MetodoPago { get; set; } = MetodoPago.Efectivo;

        [StringLength(100, ErrorMessage = "La referencia no puede superar los 100 caracteres.")]
        public string? Referencia { get; set; }

        [StringLength(500, ErrorMessage = "Las observaciones no pueden superar los 500 caracteres.")]
        public string? Observaciones { get; set; }

        public Factura Factura { get; set; } = null!;
    }
}
