using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using RepairFlow.Web.Models.Enums;

namespace RepairFlow.Web.Models
{
    public class Seguimiento
    {
        public int Id { get; set; }
        public int OrdenTrabajoId { get; set; }

        [Required(ErrorMessage = "El usuario asociado es obligatorio.")]
        [StringLength(450)]
        public string UsuarioId { get; set; } = string.Empty;

        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public EstadoOrden? EstadoAnterior { get; set; }
        public EstadoOrden EstadoNuevo { get; set; }

        [StringLength(1000, ErrorMessage = "El comentario no puede superar los 1000 caracteres.")]
        public string? Comentario { get; set; }

        public OrdenTrabajo OrdenTrabajo { get; set; } = null!;
        public IdentityUser Usuario { get; set; } = null!;
    }
}
