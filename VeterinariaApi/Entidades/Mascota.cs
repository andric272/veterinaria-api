namespace VeterinariaApi.Entidades
{
    // Mapeado a la tabla dbo.Mascotas
    public class Mascota
    {
        public int IdMascota { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Especie { get; set; } = string.Empty;
        public int IdDueno { get; set; }
    }
}
