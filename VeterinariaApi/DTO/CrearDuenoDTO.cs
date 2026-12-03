using System.ComponentModel.DataAnnotations;

namespace VeterinariaApi.DTO
{
    public class CrearDuenoDTO
    {
        [Required(ErrorMessage = "El nombre del dueño es obligatorio.")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "El nombre del dueño debe tener entre 1 y 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(30, ErrorMessage = "El teléfono no puede exceder los 30 caracteres.")]
        public string? Telefono { get; set; }
    }
}
