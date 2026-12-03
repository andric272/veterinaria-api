using Microsoft.EntityFrameworkCore;
using VeterinariaApi.DTO;
using VeterinariaApi.Entidades;
using VeterinariaApi.Infraestructura.Conexiones;

namespace VeterinariaApi.Servicios
{
    public class MascotaService : IMascotaService
    {
        private readonly VeterinariaDbContext _db;

        public MascotaService(VeterinariaDbContext db)
        {
            _db = db;
        }

        public async Task<(ResultadoCrearMascota Resultado, Mascota? Mascota)> CrearAsync(CrearMascotaDTO solicitud)
        {
            bool existeDueno = await _db.Duenos.AnyAsync(d => d.IdDueno == solicitud.IdDueno);
            if (!existeDueno)
            {
                return (ResultadoCrearMascota.DuenoNoEncontrado, null);
            }

            var mascota = new Mascota
            {
                Nombre = solicitud.Nombre.Trim(),
                Especie = solicitud.Especie.Trim(),
                IdDueno = solicitud.IdDueno
            };

            _db.Mascotas.Add(mascota);
            await _db.SaveChangesAsync();

            return (ResultadoCrearMascota.Creada, mascota);
        }

        public async Task<List<MascotaRespuestaDTO>> ListarAsync(int? idDueno = null)
        {
            var consulta = from mascota in _db.Mascotas.AsNoTracking()
                           join dueno in _db.Duenos.AsNoTracking()
                               on mascota.IdDueno equals dueno.IdDueno
                           orderby mascota.IdMascota
                           select new MascotaRespuestaDTO
                           {
                               IdMascota = mascota.IdMascota,
                               Nombre = mascota.Nombre,
                               Especie = mascota.Especie,
                               IdDueno = dueno.IdDueno,
                               NombreDueno = dueno.Nombre
                           };

            if (idDueno.HasValue)
            {
                consulta = consulta.Where(m => m.IdDueno == idDueno.Value);
            }

            return await consulta.ToListAsync();
        }

        public async Task<ResultadoEliminarMascota> EliminarAsync(int idMascota)
        {
            var mascota = await _db.Mascotas.FindAsync(idMascota);
            if (mascota == null)
            {
                return ResultadoEliminarMascota.NoEncontrada;
            }

            _db.Mascotas.Remove(mascota);
            await _db.SaveChangesAsync();

            return ResultadoEliminarMascota.Eliminada;
        }
    }
}
