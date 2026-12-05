using System.ComponentModel.DataAnnotations;
using RepairFlow.Web.Models.Enums;

namespace RepairFlow.Web.Models
{
    public class Factura
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El número de factura es obligatorio.")]
        [StringLength(50, ErrorMessage = "El número de factura no puede superar los 50 caracteres.")]
        public string NumeroFactura { get; set; } = string.Empty;

        public int OrdenTrabajoId { get; set; }
        public DateTime FechaEmision { get; set; } = DateTime.UtcNow;

        [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "El subtotal no puede ser negativo.")]
        public decimal Subtotal { get; set; }

        [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "El descuento no puede ser negativo.")]
        public decimal Descuento { get; set; }

        [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "El impuesto no puede ser negativo.")]
        public decimal Impuesto { get; set; }

        [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "El total no puede ser negativo.")]
        public decimal Total { get; set; }

        public EstadoFactura Estado { get; set; } = EstadoFactura.Pendiente;

        public OrdenTrabajo OrdenTrabajo { get; set; } = null!;
        public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
    }
}
