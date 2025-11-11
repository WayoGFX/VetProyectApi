using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_VetSmart.Models;

namespace API_VetSmart.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CitasController : ControllerBase
    {
        private readonly VetSmartDbContext _context;

        public CitasController(VetSmartDbContext context)
        {
            _context = context;
        }

        // GET: api/Citas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CitaListDto>>> GetCitas()
        {
            var citas = await _context.Citas
                .Include(c => c.Mascota)
                .Include(c => c.Usuario)
                .Include(c => c.Veterinario)
                .Select(c => new CitaListDto
                {
                    CitaId = c.CitaId,
                    MascotaId = c.MascotaId,
                    MascotaNombre = c.Mascota.Nombre,
                    MascotaFotoUrl = c.Mascota.FotoUrl,
                    UsuarioId = c.UsuarioId,
                    UsuarioNombre = c.Usuario.NombreCompleto,
                    VeterinarioId = c.VeterinarioId,
                    VeterinarioNombre = c.Veterinario.NombreCompleto,
                    FechaHora = c.FechaHora,
                    Motivo = c.Motivo,
                    CitaDescripcion = c.CitaDescripcion,
                    Notas = c.Notas,
                    Estado = c.Estado
                })
                .ToListAsync();

            return citas;
        }

        // GET: api/Citas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CitaResponseDto>> GetCita(int id)
        {
            var cita = await _context.Citas
                .Include(c => c.Mascota)
                .Include(c => c.Usuario)
                .Include(c => c.Veterinario)
                .Where(c => c.CitaId == id)
                .Select(c => new CitaResponseDto
                {
                    CitaId = c.CitaId,
                    MascotaId = c.MascotaId,
                    MascotaNombre = c.Mascota.Nombre,
                    MascotaFotoUrl = c.Mascota.FotoUrl,
                    UsuarioId = c.UsuarioId,
                    UsuarioNombre = c.Usuario.NombreCompleto,
                    VeterinarioId = c.VeterinarioId,
                    VeterinarioNombre = c.Veterinario.NombreCompleto,
                    FechaHora = c.FechaHora,
                    Motivo = c.Motivo,
                    CitaDescripcion = c.CitaDescripcion,
                    Notas = c.Notas,
                    Estado = c.Estado
                })
                .FirstOrDefaultAsync();

            if (cita == null)
            {
                return NotFound();
            }

            return cita;
        }

        // PUT: api/Citas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCita(int id, CitaUpdateDto citaDto)
        {
            var cita = await _context.Citas.FindAsync(id);

            if (cita == null)
            {
                return NotFound();
            }

            // Actualizar solo los campos permitidos
            cita.FechaHora = citaDto.FechaHora;
            cita.Motivo = citaDto.Motivo;
            cita.CitaDescripcion = citaDto.CitaDescripcion;
            cita.Notas = citaDto.Notas;
            cita.Estado = citaDto.Estado;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CitaExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Citas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<CitaResponseDto>> PostCita(CitaCreateDto citaDto)
        {
            var cita = new Cita
            {
                MascotaId = citaDto.MascotaId,
                UsuarioId = citaDto.UsuarioId,
                VeterinarioId = citaDto.VeterinarioId,
                FechaHora = citaDto.FechaHora,
                Motivo = citaDto.Motivo,
                CitaDescripcion = citaDto.CitaDescripcion,
                Notas = citaDto.Notas,
                Estado = citaDto.Estado
            };

            _context.Citas.Add(cita);
            await _context.SaveChangesAsync();

            // Obtener la cita creada con los datos relacionados
            var citaResponse = await _context.Citas
                .Include(c => c.Mascota)
                .Include(c => c.Usuario)
                .Include(c => c.Veterinario)
                .Where(c => c.CitaId == cita.CitaId)
                .Select(c => new CitaResponseDto
                {
                    CitaId = c.CitaId,
                    MascotaId = c.MascotaId,
                    MascotaNombre = c.Mascota.Nombre,
                    MascotaFotoUrl = c.Mascota.FotoUrl,
                    UsuarioId = c.UsuarioId,
                    UsuarioNombre = c.Usuario.NombreCompleto,
                    VeterinarioId = c.VeterinarioId,
                    VeterinarioNombre = c.Veterinario.NombreCompleto,
                    FechaHora = c.FechaHora,
                    Motivo = c.Motivo,
                    CitaDescripcion = c.CitaDescripcion,
                    Notas = c.Notas,
                    Estado = c.Estado
                })
                .FirstOrDefaultAsync();

            return CreatedAtAction("GetCita", new { id = cita.CitaId }, citaResponse);
        }

        // DELETE: api/Citas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCita(int id)
        {
            var cita = await _context.Citas.FindAsync(id);
            if (cita == null)
            {
                return NotFound();
            }

            _context.Citas.Remove(cita);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CitaExists(int id)
        {
            return _context.Citas.Any(e => e.CitaId == id);
        }
    }
}
