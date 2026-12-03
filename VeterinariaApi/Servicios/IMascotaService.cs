using VeterinariaApi.DTO;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Servicios
{
    public interface IMascotaService
    {
        Task<(ResultadoCrearMascota Resultado, Mascota? Mascota)> CrearAsync(CrearMascotaDTO solicitud);
        Task<List<MascotaRespuestaDTO>> ListarAsync(int? idDueno = null);
        Task<ResultadoEliminarMascota> EliminarAsync(int idMascota);
    }

    public enum ResultadoCrearMascota
    {
        Creada,
        DuenoNoEncontrado
    }

    public enum ResultadoEliminarMascota
    {
        Eliminada,
        NoEncontrada
    }
}
