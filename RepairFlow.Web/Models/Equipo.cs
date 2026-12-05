using System.ComponentModel.DataAnnotations;

namespace RepairFlow.Web.Models
{
    public class Equipo
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int MarcaId { get; set; }

        [Required(ErrorMessage = "El tipo de equipo es obligatorio.")]
        [StringLength(100, ErrorMessage = "El tipo de equipo no puede superar los 100 caracteres.")]
        public string TipoEquipo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El modelo es obligatorio.")]
        [StringLength(150, ErrorMessage = "El modelo no puede superar los 150 caracteres.")]
        public string Modelo { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "El número de serie no puede superar los 100 caracteres.")]
        public string? NumeroSerie { get; set; }

        [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
        public string? Descripcion { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

        public Cliente Cliente { get; set; } = null!;
        public Marca Marca { get; set; } = null!;
        public ICollection<OrdenTrabajo> OrdenesTrabajo { get; set; } = new List<OrdenTrabajo>();
    }
}
