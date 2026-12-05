using System.ComponentModel.DataAnnotations;

namespace RepairFlow.Web.Models
{
    public class DetalleServicio
    {
        public int Id { get; set; }
        public int OrdenTrabajoId { get; set; }
        public int ServicioId { get; set; }

        [Range(1, 100000, ErrorMessage = "La cantidad debe ser mayor que cero.")]
        public int Cantidad { get; set; } = 1;

        [Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "El precio unitario debe ser mayor que cero.")]
        public decimal PrecioUnitario { get; set; }

        [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "El costo unitario no puede ser negativo.")]
        public decimal CostoUnitario { get; set; }

        public OrdenTrabajo OrdenTrabajo { get; set; } = null!;
        public Servicio Servicio { get; set; } = null!;
    }
}
