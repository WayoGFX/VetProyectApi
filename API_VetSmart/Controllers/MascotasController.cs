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
    public class MascotasController : ControllerBase
    {
        private readonly VetSmartDbContext _context;

        public MascotasController(VetSmartDbContext context)
        {
            _context = context;
        }

        // GET: api/Mascotas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MascotaListDto>>> GetMascotas()
        {
            var mascotas = await _context.Mascotas
                .Include(m => m.Usuario)
                .Select(m => new MascotaListDto
                {
                    MascotaId = m.MascotaId,
                    UsuarioId = m.UsuarioId,
                    UsuarioNombre = m.Usuario.NombreCompleto,
                    Nombre = m.Nombre,
                    Especie = m.Especie,
                    Raza = m.Raza,
                    FechaNacimiento = m.FechaNacimiento,
                    FotoUrl = m.FotoUrl
                })
                .ToListAsync();

            return mascotas;
        }

        // GET: api/Mascotas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MascotaResponseDto>> GetMascota(int id)
        {
            var mascota = await _context.Mascotas
                .Include(m => m.Usuario)
                .Where(m => m.MascotaId == id)
                .Select(m => new MascotaResponseDto
                {
                    MascotaId = m.MascotaId,
                    UsuarioId = m.UsuarioId,
                    UsuarioNombre = m.Usuario.NombreCompleto,
                    Nombre = m.Nombre,
                    Especie = m.Especie,
                    Raza = m.Raza,
                    FechaNacimiento = m.FechaNacimiento,
                    FotoUrl = m.FotoUrl,
                    Observaciones = m.Observaciones
                })
                .FirstOrDefaultAsync();

            if (mascota == null)
            {
                return NotFound();
            }

            return mascota;
        }

        // PUT: api/Mascotas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMascota(int id, MascotaUpdateDto mascotaDto)
        {
            var mascota = await _context.Mascotas.FindAsync(id);

            if (mascota == null)
            {
                return NotFound();
            }

            // Actualizar solo los campos permitidos
            mascota.Nombre = mascotaDto.Nombre;
            mascota.Especie = mascotaDto.Especie;
            mascota.Raza = mascotaDto.Raza;
            mascota.FechaNacimiento = mascotaDto.FechaNacimiento;
            mascota.FotoUrl = mascotaDto.FotoUrl;
            mascota.Observaciones = mascotaDto.Observaciones;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MascotaExists(id))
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

        // POST: api/Mascotas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<MascotaResponseDto>> PostMascota(MascotaCreateDto mascotaDto)
        {
            var mascota = new Mascota
            {
                UsuarioId = mascotaDto.UsuarioId,
                Nombre = mascotaDto.Nombre,
                Especie = mascotaDto.Especie,
                Raza = mascotaDto.Raza,
                FechaNacimiento = mascotaDto.FechaNacimiento,
                FotoUrl = mascotaDto.FotoUrl,
                Observaciones = mascotaDto.Observaciones
            };

            _context.Mascotas.Add(mascota);
            await _context.SaveChangesAsync();

            // Obtener la mascota creada con los datos relacionados
            var mascotaResponse = await _context.Mascotas
                .Include(m => m.Usuario)
                .Where(m => m.MascotaId == mascota.MascotaId)
                .Select(m => new MascotaResponseDto
                {
                    MascotaId = m.MascotaId,
                    UsuarioId = m.UsuarioId,
                    UsuarioNombre = m.Usuario.NombreCompleto,
                    Nombre = m.Nombre,
                    Especie = m.Especie,
                    Raza = m.Raza,
                    FechaNacimiento = m.FechaNacimiento,
                    FotoUrl = m.FotoUrl,
                    Observaciones = m.Observaciones
                })
                .FirstOrDefaultAsync();

            return CreatedAtAction("GetMascota", new { id = mascota.MascotaId }, mascotaResponse);
        }

        // DELETE: api/Mascotas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMascota(int id)
        {
            var mascota = await _context.Mascotas.FindAsync(id);
            if (mascota == null)
            {
                return NotFound();
            }

            _context.Mascotas.Remove(mascota);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MascotaExists(int id)
        {
            return _context.Mascotas.Any(e => e.MascotaId == id);
        }
    }
}
