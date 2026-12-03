namespace VeterinariaApi.Entidades
{
    // Mapeado a la tabla dbo.Duenos
    public class Dueno
    {
        public int IdDueno { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Telefono { get; set; }
    }
}
