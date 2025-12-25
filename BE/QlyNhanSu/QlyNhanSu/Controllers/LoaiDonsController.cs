using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QlyNhanSu.Models;

namespace QlyNhanSu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoaiDonsController : ControllerBase
    {
        private readonly QlyNhanSuContext _context;

        public LoaiDonsController(QlyNhanSuContext context)
        {
            _context = context;
        }

        // GET: api/LoaiDons
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LoaiDon>>> GetLoaiDons()
        {
            return await _context.LoaiDons.ToListAsync();
        }

        // GET: api/LoaiDons/5
        [HttpGet("{id}")]
        public async Task<ActionResult<LoaiDon>> GetLoaiDon(int id)
        {
            var loaiDon = await _context.LoaiDons.FindAsync(id);

            if (loaiDon == null)
            {
                return NotFound();
            }

            return loaiDon;
        }

        // PUT: api/LoaiDons/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLoaiDon(int id, LoaiDon loaiDon)
        {
            if (id != loaiDon.Id)
            {
                return BadRequest();
            }

            _context.Entry(loaiDon).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LoaiDonExists(id))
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

        // POST: api/LoaiDons
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<LoaiDon>> PostLoaiDon(LoaiDon loaiDon)
        {
            _context.LoaiDons.Add(loaiDon);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetLoaiDon", new { id = loaiDon.Id }, loaiDon);
        }

        // DELETE: api/LoaiDons/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLoaiDon(int id)
        {
            var loaiDon = await _context.LoaiDons.FindAsync(id);
            if (loaiDon == null)
            {
                return NotFound();
            }

            _context.LoaiDons.Remove(loaiDon);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool LoaiDonExists(int id)
        {
            return _context.LoaiDons.Any(e => e.Id == id);
        }
    }
}
