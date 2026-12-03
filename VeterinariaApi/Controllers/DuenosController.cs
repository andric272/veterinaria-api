using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinariaApi.DTO;
using VeterinariaApi.Entidades;
using VeterinariaApi.Infraestructura.Conexiones;

namespace VeterinariaApi.Controllers
{
    [ApiController]
    [Route("api/duenos")]
    public class DuenosController : ControllerBase
    {
        private readonly VeterinariaDbContext _context;

        public DuenosController(VeterinariaDbContext context)
        {
            _context = context;
        }

        // POST: api/duenos
        [HttpPost]
        public async Task<ActionResult<Dueno>> Crear([FromBody] CrearDuenoDTO solicitud)
        {
            if (string.IsNullOrWhiteSpace(solicitud.Nombre))
            {
                return BadRequest(new { mensaje = "El nombre del dueño es obligatorio." });
            }

            var dueno = new Dueno
            {
                Nombre = solicitud.Nombre.Trim(),
                Telefono = string.IsNullOrWhiteSpace(solicitud.Telefono) ? null : solicitud.Telefono.Trim()
            };

            _context.Duenos.Add(dueno);
            await _context.SaveChangesAsync();

            return StatusCode(StatusCodes.Status201Created, dueno);
        }

        // GET: api/duenos
        [HttpGet]
        public async Task<ActionResult<List<Dueno>>> Listar()
        {
            var duenos = await _context.Duenos
                .AsNoTracking()
                .OrderBy(d => d.IdDueno)
                .ToListAsync();

            return Ok(duenos);
        }
    }
}
