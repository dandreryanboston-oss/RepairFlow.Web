using System.ComponentModel.DataAnnotations;

namespace RepairFlow.Web.Models
{
    public class Servicio
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del servicio es obligatorio.")]
        [StringLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
        public string? Descripcion { get; set; }

        [Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "El precio debe ser mayor que cero.")]
        public decimal Precio { get; set; }

        [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "El costo no puede ser negativo.")]
        public decimal Costo { get; set; }

        public bool Activo { get; set; } = true;
        public ICollection<DetalleServicio> DetallesServicio { get; set; } = new List<DetalleServicio>();
    }
}
