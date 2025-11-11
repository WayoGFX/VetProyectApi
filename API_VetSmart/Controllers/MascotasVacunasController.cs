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
    public class MascotasVacunasController : ControllerBase
    {
        private readonly VetSmartDbContext _context;

        public MascotasVacunasController(VetSmartDbContext context)
        {
            _context = context;
        }

        // GET: api/MascotasVacunas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MascotaVacuna>>> GetMascotaVacunas()
        {
            return await _context.MascotaVacunas.ToListAsync();
        }

        // GET: api/MascotasVacunas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MascotaVacuna>> GetMascotaVacuna(int id)
        {
            var mascotaVacuna = await _context.MascotaVacunas.FindAsync(id);

            if (mascotaVacuna == null)
            {
                return NotFound();
            }

            return mascotaVacuna;
        }

        // PUT: api/MascotasVacunas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMascotaVacuna(int id, MascotaVacuna mascotaVacuna)
        {
            if (id != mascotaVacuna.MascotaVacunaId)
            {
                return BadRequest();
            }

            _context.Entry(mascotaVacuna).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MascotaVacunaExists(id))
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

        // POST: api/MascotasVacunas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<MascotaVacuna>> PostMascotaVacuna(MascotaVacuna mascotaVacuna)
        {
            _context.MascotaVacunas.Add(mascotaVacuna);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetMascotaVacuna", new { id = mascotaVacuna.MascotaVacunaId }, mascotaVacuna);
        }

        // DELETE: api/MascotasVacunas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMascotaVacuna(int id)
        {
            var mascotaVacuna = await _context.MascotaVacunas.FindAsync(id);
            if (mascotaVacuna == null)
            {
                return NotFound();
            }

            _context.MascotaVacunas.Remove(mascotaVacuna);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MascotaVacunaExists(int id)
        {
            return _context.MascotaVacunas.Any(e => e.MascotaVacunaId == id);
        }
    }
}
