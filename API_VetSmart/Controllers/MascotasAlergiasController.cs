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
    public class MascotasAlergiasController : ControllerBase
    {
        private readonly VetSmartDbContext _context;

        public MascotasAlergiasController(VetSmartDbContext context)
        {
            _context = context;
        }

        // GET: api/MascotasAlergias
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MascotaAlergia>>> GetMascotaAlergias()
        {
            return await _context.MascotaAlergias.ToListAsync();
        }

        // GET: api/MascotasAlergias/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MascotaAlergia>> GetMascotaAlergia(int id)
        {
            var mascotaAlergia = await _context.MascotaAlergias.FindAsync(id);

            if (mascotaAlergia == null)
            {
                return NotFound();
            }

            return mascotaAlergia;
        }

        // PUT: api/MascotasAlergias/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMascotaAlergia(int id, MascotaAlergia mascotaAlergia)
        {
            if (id != mascotaAlergia.MascotaAlergiaId)
            {
                return BadRequest();
            }

            _context.Entry(mascotaAlergia).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MascotaAlergiaExists(id))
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

        // POST: api/MascotasAlergias
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<MascotaAlergia>> PostMascotaAlergia(MascotaAlergia mascotaAlergia)
        {
            _context.MascotaAlergias.Add(mascotaAlergia);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetMascotaAlergia", new { id = mascotaAlergia.MascotaAlergiaId }, mascotaAlergia);
        }

        // DELETE: api/MascotasAlergias/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMascotaAlergia(int id)
        {
            var mascotaAlergia = await _context.MascotaAlergias.FindAsync(id);
            if (mascotaAlergia == null)
            {
                return NotFound();
            }

            _context.MascotaAlergias.Remove(mascotaAlergia);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MascotaAlergiaExists(int id)
        {
            return _context.MascotaAlergias.Any(e => e.MascotaAlergiaId == id);
        }
    }
}
