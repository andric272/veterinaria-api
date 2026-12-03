using System.ComponentModel.DataAnnotations;

namespace VeterinariaApi.DTO
{
    public class CrearMascotaDTO
    {
        [Required(ErrorMessage = "El nombre de la mascota es obligatorio.")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "El nombre de la mascota debe tener entre 1 y 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La especie es obligatoria.")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "La especie debe tener entre 1 y 50 caracteres.")]
        public string Especie { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "El ID del dueño debe ser un valor mayor a 0.")]
        public int IdDueno { get; set; }
    }
}
