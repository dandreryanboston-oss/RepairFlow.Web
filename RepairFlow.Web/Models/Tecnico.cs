using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace RepairFlow.Web.Models
{
    public class Tecnico
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El usuario asociado es obligatorio.")]
        [StringLength(450)]
        public string UsuarioId { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del técnico es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido del técnico es obligatorio.")]
        [StringLength(100, ErrorMessage = "El apellido no puede superar los 100 caracteres.")]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "La especialidad es obligatoria.")]
        [StringLength(150, ErrorMessage = "La especialidad no puede superar los 150 caracteres.")]
        public string Especialidad { get; set; } = string.Empty;

        [Phone(ErrorMessage = "El teléfono no tiene un formato válido.")]
        [StringLength(30, ErrorMessage = "El teléfono no puede superar los 30 caracteres.")]
        public string? Telefono { get; set; }

        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo electrónico no tiene un formato válido.")]
        [StringLength(256, ErrorMessage = "El correo electrónico no puede superar los 256 caracteres.")]
        public string Correo { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;

        public IdentityUser Usuario { get; set; } = null!;
        public ICollection<OrdenTrabajo> OrdenesTrabajo { get; set; } = new List<OrdenTrabajo>();
    }
}
