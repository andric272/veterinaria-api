namespace VeterinariaApi.DTO
{
    public class MascotaRespuestaDTO
    {
        public int IdMascota { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Especie { get; set; } = string.Empty;
        public int IdDueno { get; set; }
        public string NombreDueno { get; set; } = string.Empty;
    }
}
