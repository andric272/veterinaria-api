using Microsoft.AspNetCore.Mvc;
using VeterinariaApi.DTO;
using VeterinariaApi.Servicios;

namespace VeterinariaApi.Controllers
{
    [ApiController]
    [Route("api/mascotas")]
    public class MascotasController : ControllerBase
    {
        private readonly IMascotaService _mascotaService;

        public MascotasController(IMascotaService mascotaService)
        {
            _mascotaService = mascotaService;
        }

        // POST: api/mascotas
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearMascotaDTO solicitud)
        {
            if (string.IsNullOrWhiteSpace(solicitud.Nombre))
            {
                return BadRequest(new { mensaje = "El nombre de la mascota es obligatorio." });
            }

            if (string.IsNullOrWhiteSpace(solicitud.Especie))
            {
                return BadRequest(new { mensaje = "La especie es obligatoria." });
            }

            var (resultado, mascota) = await _mascotaService.CrearAsync(solicitud);

            return resultado switch
            {
                ResultadoCrearMascota.Creada => StatusCode(StatusCodes.Status201Created, mascota),
                ResultadoCrearMascota.DuenoNoEncontrado => NotFound(new { mensaje = $"No existe un dueño con ID {solicitud.IdDueno}." }),
                _ => StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Ocurrió un error inesperado al registrar la mascota." })
            };
        }

        // GET: api/mascotas o GET: api/mascotas?idDueno=1
        [HttpGet]
        public async Task<ActionResult<List<MascotaRespuestaDTO>>> Listar([FromQuery] int? idDueno = null)
        {
            if (idDueno.HasValue && idDueno.Value <= 0)
            {
                return BadRequest(new { mensaje = "El ID del dueño debe ser un número positivo." });
            }

            var mascotas = await _mascotaService.ListarAsync(idDueno);
            return Ok(mascotas);
        }

        // DELETE: api/mascotas/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { mensaje = "El ID de la mascota debe ser un número positivo." });
            }

            var resultado = await _mascotaService.EliminarAsync(id);

            return resultado switch
            {
                ResultadoEliminarMascota.Eliminada => NoContent(),
                ResultadoEliminarMascota.NoEncontrada => NotFound(new { mensaje = $"No existe una mascota con ID {id}." }),
                _ => StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Ocurrió un error inesperado al eliminar la mascota." })
            };
        }
    }
}
